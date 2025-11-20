using System.Collections.Concurrent;
using Talabat.Application.Interfaces;
using Talabat.Core.Entities.Application.Products;
using Microsoft.AspNetCore.Hosting;
using Talabat.Application.Enums;
namespace Talabat.Api.Image
{

    //public class ImageUploadService : IImageUploadService
    //{
    //    private readonly IWebHostEnvironment _env;
    //    private readonly ILogger<ImageUploadService> _logger;

    //    public ImageUploadService(IWebHostEnvironment env, ILogger<ImageUploadService> logger)
    //    {
    //        _env = env;
    //        _logger = logger;
    //    }

    //    public async Task<List<ProductImage>> UploadProductImagesAsync(
    //        int productId,
    //        List<IFormFile> files,
    //        int chunkSize = 5)
    //    {
    //        if (files == null || !files.Any())
    //            return new List<ProductImage>();

    //        var uploadedImages = new System.Collections.Concurrent.ConcurrentBag<ProductImage>();
    //        var errors = new System.Collections.Concurrent.ConcurrentBag<Exception>();

    //        // تقسيم الملفات إلى مجموعات
    //        var fileArray = files.ToArray();
    //        for (int i = 0; i < fileArray.Length; i += chunkSize)
    //        {
    //            var chunk = fileArray.Skip(i).Take(chunkSize);

    //            // معالجة كل مجموعة بشكل متوازي
    //            var tasks = chunk.Select(async file =>
    //            {
    //                try
    //                {
    //                    var productImage = await ProcessSingleImage(productId, file);
    //                    uploadedImages.Add(productImage);
    //                    _logger.LogInformation($"Uploaded: {file.FileName}");
    //                }
    //                catch (Exception ex)
    //                {
    //                    _logger.LogError(ex, $"Failed to upload: {file.FileName}");
    //                    errors.Add(ex);
    //                }
    //            });

    //            await Task.WhenAll(tasks);
    //        }

    //        if (errors.Any())
    //            throw new AggregateException("Some images failed to upload", errors);

    //        return uploadedImages.ToList();
    //    }

    //    private async Task<ProductImage> ProcessSingleImage(int productId, IFormFile file)
    //    {
    //        // التحقق من صحة الملف
    //        if (file.Length == 0)
    //            throw new ArgumentException("File is empty");

    //        if (file.Length > 10 * 1024 * 1024) // 10MB حد أقصى
    //            throw new ArgumentException("File too large");

    //        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    //        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
    //        if (!allowedExtensions.Contains(extension))
    //            throw new ArgumentException("Invalid file type");

    //        // إنشاء اسم ملف فريد
    //        string fileName = $"{Guid.NewGuid()}{extension}";
    //        string folderPath = Path.Combine(_env.WebRootPath, "product-images");

    //        if (!Directory.Exists(folderPath))
    //            Directory.CreateDirectory(folderPath);

    //        string fullPath = Path.Combine(folderPath, fileName);

    //        // حفظ الملف
    //        using (var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, useAsync: true))
    //        {
    //            await file.CopyToAsync(stream);
    //        }

    //        return new ProductImage
    //        {
    //            ProductId = productId,
    //            ImageUrl = $"/product-images/{fileName}",
    //            AltText = Path.GetFileNameWithoutExtension(file.FileName),
    //            IsPrimary = false
    //        };
    //    }
    //}
    public class ImageUploadService : IImageUploadService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<ImageUploadService> _logger;

        public ImageUploadService(IWebHostEnvironment env, ILogger<ImageUploadService> logger)
        {
            _env = env;
            _logger = logger;
        }

        public async Task<List<ProductImage>> UploadProductImagesAsync(
            int productId,
            List<IFormFile> files,
            int chunkSize = 5,
            UploadMethod method = UploadMethod.TaskWhenAll)
        {
            if (files == null || !files.Any())
                return new List<ProductImage>();

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var uploadedImages = new ConcurrentBag<ProductImage>();
            var errors = new ConcurrentBag<Exception>();
            var totalSize = files.Sum(f => f.Length);

            _logger.LogInformation($"🚀 Starting upload of {files.Count} files ({totalSize / 1024 / 1024} MB) using {method}");

            // تقسيم الملفات إلى chunks
            var fileChunks = files
                .Select((file, index) => new { File = file, Index = index })
                .GroupBy(x => x.Index / chunkSize)
                .Select(g => g.Select(x => x.File).ToList())
                .ToList();

            _logger.LogInformation($"📦 Split into {fileChunks.Count} chunks");

            // اختيار الطريقة بناءً على الـ method
            switch (method)
            {
                case UploadMethod.TaskWhenAll:
                    await UploadUsingTaskWhenAll(productId, fileChunks, uploadedImages, errors);
                    break;

                case UploadMethod.ParallelForEach:
                    await UploadUsingParallelForEach(productId, fileChunks, uploadedImages, errors);
                    break;

                default:
                    await UploadUsingTaskWhenAll(productId, fileChunks, uploadedImages, errors);
                    break;
            }

            stopwatch.Stop();

            if (errors.Any())
            {
                _logger.LogWarning($"⚠️ {errors.Count} files failed out of {files.Count}");
                throw new AggregateException($"{errors.Count} images failed to upload", errors);
            }

            // إحصائيات الأداء
            var totalTime = stopwatch.Elapsed.TotalSeconds;
            var speed = totalSize / totalTime / 1024 / 1024;

            _logger.LogInformation($"🎊 Upload Completed ({method}):");
            _logger.LogInformation($"   📊 Files: {uploadedImages.Count}/{files.Count}");
            _logger.LogInformation($"   ⏱️  Total Time: {totalTime:F2}s");
            _logger.LogInformation($"   💾 Total Size: {totalSize / 1024 / 1024:F2} MB");
            _logger.LogInformation($"   🚀 Speed: {speed:F2} MB/s");
            _logger.LogInformation($"   📈 Avg Time per File: {totalTime / files.Count * 1000:F0}ms");

            return uploadedImages.ToList();
        }

        // الطريقة الأولى: Task.WhenAll (الأسرع)
        private async Task UploadUsingTaskWhenAll(
            int productId,
            List<List<IFormFile>> fileChunks,
            ConcurrentBag<ProductImage> uploadedImages,
            ConcurrentBag<Exception> errors)
        {
            _logger.LogInformation($"⚡ Using FAST METHOD: Task.WhenAll");

            var allChunkTasks = fileChunks.Select(async chunk =>
            {
                var chunkStopwatch = System.Diagnostics.Stopwatch.StartNew();
                _logger.LogInformation($"🔄 Processing chunk with {chunk.Count} files (Task.WhenAll)");

                var fileTasks = chunk.Select(async file =>
                {
                    try
                    {
                        var fileStopwatch = System.Diagnostics.Stopwatch.StartNew();
                        var productImage = await ProcessSingleImage(productId, file);
                        uploadedImages.Add(productImage);
                        fileStopwatch.Stop();

                        _logger.LogInformation($"⚡ FAST Uploaded: {file.FileName} in {fileStopwatch.ElapsedMilliseconds}ms");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"❌ Failed to upload: {file.FileName}");
                        errors.Add(ex);
                    }
                });

                await Task.WhenAll(fileTasks);
                chunkStopwatch.Stop();
                _logger.LogInformation($"🎉 FAST Completed chunk in {chunkStopwatch.ElapsedMilliseconds}ms");
            });

            await Task.WhenAll(allChunkTasks);
        }

        // الطريقة الثانية: Parallel.ForEach (الأكثر أماناً)
        private async Task UploadUsingParallelForEach(
            int productId,
            List<List<IFormFile>> fileChunks,
            ConcurrentBag<ProductImage> uploadedImages,
            ConcurrentBag<Exception> errors)
        {
            _logger.LogInformation($"🛡️ Using SAFE METHOD: Parallel.ForEach");

            await Parallel.ForEachAsync(fileChunks, async (chunk, cancellationToken) =>
            {
                var chunkStopwatch = System.Diagnostics.Stopwatch.StartNew();
                _logger.LogInformation($"🔄 Processing chunk with {chunk.Count} files (Parallel.ForEach)");

                var chunkTasks = chunk.Select(async file =>
                {
                    try
                    {
                        var fileStopwatch = System.Diagnostics.Stopwatch.StartNew();
                        var productImage = await ProcessSingleImage(productId, file);
                        uploadedImages.Add(productImage);
                        fileStopwatch.Stop();

                        _logger.LogInformation($"🛡️ SAFE Uploaded: {file.FileName} in {fileStopwatch.ElapsedMilliseconds}ms");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"❌ Failed to upload: {file.FileName}");
                        errors.Add(ex);
                    }
                });

                await Task.WhenAll(chunkTasks);
                chunkStopwatch.Stop();
                _logger.LogInformation($"🎉 SAFE Completed chunk in {chunkStopwatch.ElapsedMilliseconds}ms");
            });
        }

        private async Task<ProductImage> ProcessSingleImage(int productId, IFormFile file)
        {
            if (file.Length == 0)
                throw new ArgumentException("File is empty");

            if (file.Length > 10 * 1024 * 1024)
                throw new ArgumentException("File too large");

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                throw new ArgumentException("Invalid file type");

            string fileName = $"{Guid.NewGuid()}{extension}";
            string folderPath = Path.Combine(_env.WebRootPath, "product-images");
            Directory.CreateDirectory(folderPath);

            string fullPath = Path.Combine(folderPath, fileName);

            await using var fileStream = new FileStream(
                fullPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 65536,
                useAsync: true);

            await file.CopyToAsync(fileStream);

            return new ProductImage
            {
                ProductId = productId,
                ImageUrl = $"/product-images/{fileName}",
                AltText = Path.GetFileNameWithoutExtension(file.FileName),
                IsPrimary = false
            };
        }
    }
}