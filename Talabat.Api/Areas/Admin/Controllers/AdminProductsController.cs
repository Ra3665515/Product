using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.Application.DTOs.Product;
using Talabat.Application.Enums;
using Talabat.Application.Interfaces;
using Talabat.Application.MediatorDesignPattern.Commands.ProductCommands;
using Talabat.Application.MediatorDesignPattern.Queries.ProductQueries;
using Talabat.Core.Entities.Application.Products;

namespace Talabat.Api.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]

    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IImageUploadService _imageUploadService;
        private readonly IWebHostEnvironment _env;

        public ProductsController(
            IMediator mediator,
            IImageUploadService imageUploadService,
            IWebHostEnvironment env)
        {
            _mediator = mediator;
            _imageUploadService = imageUploadService;
            _env = env;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllProducts([FromQuery] GetProductQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateProduct([FromForm] CreateProductRequest request)
        {
            try
            {
                var stopwatch = System.Diagnostics.Stopwatch.StartNew();

                var createCommand = new CreateProductCommand
                {
                    Product = new CreateProductDto
                    {
                        Name = request.Name,
                        Description = request.Description,
                        Price = request.Price,
                        ProductBrandId = request.ProductBrandId,
                        ProductTypeId = request.ProductTypeId,
                        Images = request.Images,
                        UploadMethod = request.UploadMethod,
                        ChunkSize = request.ChunkSize
                    },
                    CreatedBy = User.Identity?.Name ?? "Admin" 
                };

                var result = await _mediator.Send(createCommand);

                stopwatch.Stop();

                return Ok(new
                {
                    success = true,
                    message = "Product created successfully",
                    data = result,
                    totalTime = $"{stopwatch.Elapsed.TotalSeconds:F2} seconds",
                    uploadMethod = request.UploadMethod.ToString(),
                    chunkSize = request.ChunkSize,
                    notificationsSent = true // ← إضافة للإشارة إن الـ notifications اتبعتت
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        //[HttpPost("test-upload-speed")]
        //[Consumes("multipart/form-data")]
        //public async Task<IActionResult> TestUploadSpeed([FromForm] List<IFormFile> images)
        //{
        //    try
        //    {
        //        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        //        var totalSize = images.Sum(f => f.Length);

        //        // اختبار سرعة الرفع بدون حفظ في قاعدة البيانات
        //        var uploadedImages = await _imageUploadService.UploadProductImagesAsync(0, images, chunkSize: 3);

        //        stopwatch.Stop();

        //        foreach (var image in uploadedImages)
        //        {
        //            var filePath = Path.Combine(_env.WebRootPath, image.ImageUrl.TrimStart('/'));
        //            if (System.IO.File.Exists(filePath))
        //            {
        //                System.IO.File.Delete(filePath);
        //            }
        //        }

        //        var result = new
        //        {
        //            TotalFiles = images.Count,
        //            TotalSizeMB = totalSize / 1024 / 1024,
        //            TotalTimeSeconds = stopwatch.Elapsed.TotalSeconds,
        //            SpeedMBps = totalSize / stopwatch.Elapsed.TotalSeconds / 1024 / 1024,
        //            AverageTimePerFileMs = stopwatch.Elapsed.TotalMilliseconds / images.Count
        //        };

        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Upload speed test completed",
        //            metrics = result
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { success = false, message = ex.Message });
        //    }
        //}

        //[HttpPost("compare-methods")]
        //[Consumes("multipart/form-data")]
        //public async Task<IActionResult> CompareUploadMethods(
        //    [FromForm] List<IFormFile> images,
        //    [FromQuery] UploadMethod method = UploadMethod.TaskWhenAll,
        //    [FromQuery] int chunkSize = 5)
        //{
        //    try
        //    {
        //        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        //        var totalSize = images.Sum(f => f.Length);

        //        var uploadedImages = await _imageUploadService.UploadProductImagesAsync(
        //            0, images, chunkSize, method);

        //        stopwatch.Stop();

        //        // تنظيف الملفات
        //        foreach (var image in uploadedImages)
        //        {
        //            var filePath = Path.Combine(_env.WebRootPath, image.ImageUrl.TrimStart('/'));
        //            if (System.IO.File.Exists(filePath))
        //            {
        //                System.IO.File.Delete(filePath);
        //            }
        //        }

        //        var result = new
        //        {
        //            TotalFiles = images.Count,
        //            TotalSizeMB = totalSize / 1024 / 1024,
        //            TotalTimeSeconds = stopwatch.Elapsed.TotalSeconds,
        //            SpeedMBps = totalSize / stopwatch.Elapsed.TotalSeconds / 1024 / 1024,
        //            AverageTimePerFileMs = stopwatch.Elapsed.TotalMilliseconds / images.Count,
        //            ChunkSize = chunkSize,
        //            UploadMethod = method.ToString()
        //        };

        //        return Ok(new
        //        {
        //            success = true,
        //            message = $"Upload test completed using {method}",
        //            metrics = result
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { success = false, message = ex.Message });
        //    }
        //}


        //[HttpPost("fast")]
        //[Consumes("multipart/form-data")]
        //public async Task<IActionResult> CreateProductFast([FromForm] CreateProductRequest request)
        //{
        //    request.UploadMethod = UploadMethod.TaskWhenAll;
        //    request.ChunkSize = 3;

        //    return await CreateProduct(request);
        //}

        //[HttpPost("safe")]
        //[Consumes("multipart/form-data")]
        //public async Task<IActionResult> CreateProductSafe([FromForm] CreateProductRequest request)
        //{
        //    request.UploadMethod = UploadMethod.ParallelForEach;
        //    request.ChunkSize = 5;

        //    return await CreateProduct(request);
        //}

        //[HttpPost("custom")]
        //[Consumes("multipart/form-data")]
        //public async Task<IActionResult> CreateProductCustom(
        //    [FromForm] CreateProductRequest request,
        //    [FromQuery] UploadMethod method = UploadMethod.TaskWhenAll,
        //    [FromQuery] int chunkSize = 5)
        //{
        //    // استخدام الإعدادات المخصصة
        //    request.UploadMethod = method;
        //    request.ChunkSize = chunkSize;

        //    return await CreateProduct(request);
        //}

        [HttpPost("optimized")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateProductOptimized(
            [FromForm] string name,
            [FromForm] string description,
            [FromForm] decimal price,
            [FromForm] int productBrandId,
            [FromForm] int productTypeId,
            [FromForm] List<IFormFile> files,
            [FromQuery] int chunkSize = 5)
        {
            try
            {
                var command = new CreateProductCommand
                {
                    Product = new CreateProductDto
                    {
                        Name = name,
                        Description = description,
                        Price = price,
                        ProductBrandId = productBrandId,
                        ProductTypeId = productTypeId,
                        Images = files,
                        ChunkSize = chunkSize
                    }
                };

                var result = await _mediator.Send(command);
                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductCommand command)
        {
            command.ProductId = id;
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var command = new DeleteProductCommand { ProductId = id };
            var result = await _mediator.Send(command);
            return Ok(result);
        }

       
    

    public class CreateProductRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int ProductBrandId { get; set; }
        public int ProductTypeId { get; set; }
        public List<IFormFile> Images { get; set; } = new List<IFormFile>();

        public UploadMethod UploadMethod { get; set; } = UploadMethod.TaskWhenAll;
        public int ChunkSize { get; set; } = 5;
    }
}

   
}