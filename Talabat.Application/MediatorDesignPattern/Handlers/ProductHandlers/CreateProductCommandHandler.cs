using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Talabat.Application.DTOs.Product;
using Talabat.Application.Enums;
using Talabat.Application.Interfaces;
using Talabat.Application.MediatorDesignPattern.Commands.ProductCommands;
using Talabat.Core.Entities.Application.Products;
using Talabat.Core.Interfaces;
using Talabat.Core.Specifications;
using Talabat.Core.Specifications.ProductSpecification;

namespace Talabat.Application.MediatorDesignPattern.Handlers.ProductHandlers
{
    using global::Talabat.Application.Notifications.Events;
    using global::Talabat.Application.Notifications.Interfaces;
    //public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly IImageUploadService _imageUploadService;
    //    private readonly IMapper _mapper;
    //    private readonly IHostEnvironment _env;
    //    private readonly ILogger<CreateProductCommandHandler> _logger;

    //    public CreateProductCommandHandler(
    //        IUnitOfWork unitOfWork,
    //        IImageUploadService imageUploadService,
    //        IMapper mapper,
    //        IHostEnvironment env,
    //        ILogger<CreateProductCommandHandler> logger)
    //    {
    //        _unitOfWork = unitOfWork;
    //        _imageUploadService = imageUploadService;
    //        _mapper = mapper;
    //        _env = env;
    //        _logger = logger;
    //    }

    //    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    //    {
    //        var productRepo = _unitOfWork.Repository<Product>();
    //        var productImageRepo = _unitOfWork.Repository<ProductImage>();

    //        await _unitOfWork.BeginTransactionAsync();

    //        try
    //        {
    //            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

    //            ValidateProductRequest(request);

    //            var product = new Product
    //            {
    //                Name = request.Product.Name,
    //                Description = request.Product.Description,
    //                Price = request.Product.Price,
    //                ProductBrandId = request.Product.ProductBrandId,
    //                ProductTypeId = request.Product.ProductTypeId,
    //                CreatedAt = DateTime.UtcNow
    //            };

    //            var createdProduct = await productRepo.AddAsync(product);
    //            await _unitOfWork.Complete();

    //            // 3 Chunk + Parallel 
    //            List<ProductImage> uploadedImages = new List<ProductImage>();
    //            if (request.Product.Images != null && request.Product.Images.Any())
    //            {
    //                var uploadStopwatch = System.Diagnostics.Stopwatch.StartNew();

    //                var chunkSize = request.Product.ChunkSize > 0 ? request.Product.ChunkSize : 3;
    //                var uploadMethod = request.Product.UploadMethod;

    //                uploadedImages = await _imageUploadService.UploadProductImagesAsync(
    //                    createdProduct.Id,
    //                    request.Product.Images,
    //                    chunkSize: chunkSize,
    //                    method: uploadMethod);

    //                uploadStopwatch.Stop();
    //                _logger.LogInformation($" Image upload completed in {uploadStopwatch.Elapsed.TotalSeconds:F2}s using {uploadMethod} - {uploadedImages.Count} images");

    //                // 
    //                foreach (var image in uploadedImages)
    //                {
    //                    await productImageRepo.AddAsync(image);
    //                }

    //                // primary
    //                if (uploadedImages.Any())
    //                {
    //                    var firstImage = uploadedImages.First();
    //                    firstImage.IsPrimary = true;
    //                    await productImageRepo.UpdateAsync(firstImage);
    //                }

    //                await _unitOfWork.Complete();
    //            }

    //            await _unitOfWork.CommitTransactionAsync();
    //            stopwatch.Stop();

    //            _logger.LogInformation($" Product '{request.Product.Name}' created successfully in {stopwatch.Elapsed.TotalSeconds:F2}s");

    //            var spec = new ProductWithBrandAndTypeSpecification(createdProduct.Id);
    //            var productWithIncludes = await productRepo.GetByIdWithSpecAsync(spec);

    //            return _mapper.Map<ProductDto>(productWithIncludes);
    //        }
    //        catch (Exception ex)
    //        {
    //            await _unitOfWork.RollbackTransactionAsync();
    //            _logger.LogError(ex, " Failed to create product: {ProductName}", request.Product.Name);
    //            throw new Exception($"Failed to create product: {ex.Message}", ex);
    //        }
    //    }

    //    private void ValidateProductRequest(CreateProductCommand request)
    //    {
    //        if (request.Product == null)
    //            throw new ArgumentNullException(nameof(request.Product));

    //        if (string.IsNullOrWhiteSpace(request.Product.Name))
    //            throw new ArgumentException("Product name is required");

    //        if (request.Product.Price <= 0)
    //            throw new ArgumentException("Product price must be greater than 0");

    //        if (request.Product.ProductBrandId <= 0)
    //            throw new ArgumentException("Product brand is required");

    //        if (request.Product.ProductTypeId <= 0)
    //            throw new ArgumentException("Product type is required");

    //        if (request.Product.ChunkSize <= 0)
    //        {
    //            request.Product.ChunkSize = 3; 
    //        }

    //        if (request.Product.ChunkSize > 20)
    //        {
    //            request.Product.ChunkSize = 20; // حد أقصى
    //            _logger.LogWarning($"ChunkSize too large, set to maximum: 20");
    //        }
    //    }
    //}
  
        public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
        {
            private readonly IUnitOfWork _unitOfWork;
            private readonly IImageUploadService _imageUploadService;
            private readonly IMapper _mapper;
            private readonly IHostEnvironment _env;
            private readonly ILogger<CreateProductCommandHandler> _logger;
            private readonly IProductNotifier _productNotifier; // ← إضافة هذا

            public CreateProductCommandHandler(
                IUnitOfWork unitOfWork,
                IImageUploadService imageUploadService,
                IMapper mapper,
                IHostEnvironment env,
                ILogger<CreateProductCommandHandler> logger,
                IProductNotifier productNotifier) // ← إضافة هذا
            {
                _unitOfWork = unitOfWork;
                _imageUploadService = imageUploadService;
                _mapper = mapper;
                _env = env;
                _logger = logger;
                _productNotifier = productNotifier;
            }

            public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
            {
                var productRepo = _unitOfWork.Repository<Product>();
                var productImageRepo = _unitOfWork.Repository<ProductImage>();

                await _unitOfWork.BeginTransactionAsync();

                try
                {
                    var stopwatch = System.Diagnostics.Stopwatch.StartNew();

                    ValidateProductRequest(request);

                    var product = new Product
                    {
                        Name = request.Product.Name,
                        Description = request.Product.Description,
                        Price = request.Product.Price,
                        ProductBrandId = request.Product.ProductBrandId,
                        ProductTypeId = request.Product.ProductTypeId,
                        CreatedAt = DateTime.UtcNow
                    };

                    var createdProduct = await productRepo.AddAsync(product);
                    await _unitOfWork.Complete();

                    // 3 Chunk + Parallel 
                    List<ProductImage> uploadedImages = new List<ProductImage>();
                    if (request.Product.Images != null && request.Product.Images.Any())
                    {
                        var uploadStopwatch = System.Diagnostics.Stopwatch.StartNew();

                        var chunkSize = request.Product.ChunkSize > 0 ? request.Product.ChunkSize : 3;
                        var uploadMethod = request.Product.UploadMethod;

                        uploadedImages = await _imageUploadService.UploadProductImagesAsync(
                            createdProduct.Id,
                            request.Product.Images,
                            chunkSize: chunkSize,
                            method: uploadMethod);

                        uploadStopwatch.Stop();
                        _logger.LogInformation($" Image upload completed in {uploadStopwatch.Elapsed.TotalSeconds:F2}s using {uploadMethod} - {uploadedImages.Count} images");

                        // 
                        foreach (var image in uploadedImages)
                        {
                            await productImageRepo.AddAsync(image);
                        }

                        // primary
                        if (uploadedImages.Any())
                        {
                            var firstImage = uploadedImages.First();
                            firstImage.IsPrimary = true;
                            await productImageRepo.UpdateAsync(firstImage);
                        }

                        await _unitOfWork.Complete();
                    }

                    await _unitOfWork.CommitTransactionAsync();
                    stopwatch.Stop();

                    _logger.LogInformation($" Product '{request.Product.Name}' created successfully in {stopwatch.Elapsed.TotalSeconds:F2}s");

                    var productEvent = new ProductCreatedEvent
                    {
                        ProductId = createdProduct.Id,
                        ProductName = createdProduct.Name,
                        Price = createdProduct.Price,
                        CreatedBy = request.CreatedBy ?? "Admin", 
                        CreatedAt = DateTime.UtcNow
                    };

                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await _productNotifier.NotifyAllAsync(productEvent);
                            _logger.LogInformation($" Notifications sent for product: {productEvent.ProductName}");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $" Error sending notifications for product: {productEvent.ProductName}");
                        }
                    });
                    // Notifications 

                    var spec = new ProductWithBrandAndTypeSpecification(createdProduct.Id);
                    var productWithIncludes = await productRepo.GetByIdWithSpecAsync(spec);

                    return _mapper.Map<ProductDto>(productWithIncludes);
                }
                catch (Exception ex)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    _logger.LogError(ex, " Failed to create product: {ProductName}", request.Product.Name);
                    throw new Exception($"Failed to create product: {ex.Message}", ex);
                }
            }

            private void ValidateProductRequest(CreateProductCommand request)
            {
                if (request.Product == null)
                    throw new ArgumentNullException(nameof(request.Product));

                if (string.IsNullOrWhiteSpace(request.Product.Name))
                    throw new ArgumentException("Product name is required");

                if (request.Product.Price <= 0)
                    throw new ArgumentException("Product price must be greater than 0");

                if (request.Product.ProductBrandId <= 0)
                    throw new ArgumentException("Product brand is required");

                if (request.Product.ProductTypeId <= 0)
                    throw new ArgumentException("Product type is required");

                if (request.Product.ChunkSize <= 0)
                {
                    request.Product.ChunkSize = 3;
                }

                if (request.Product.ChunkSize > 20)
                {
                    request.Product.ChunkSize = 20; // حد أقصى
                    _logger.LogWarning($"ChunkSize too large, set to maximum: 20");
                }
            }
        }
    }
