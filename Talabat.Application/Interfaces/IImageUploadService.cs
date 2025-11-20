using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.Enums;
using Talabat.Core.Entities.Application.Products;

namespace Talabat.Application.Interfaces
{
   
    public interface IImageUploadService
    {
        Task<List<ProductImage>> UploadProductImagesAsync(
            int productId,
            List<IFormFile> files,
            int chunkSize = 5,
            UploadMethod method = UploadMethod.TaskWhenAll);
    }

    
    public class UploadResult
    {
        public List<ProductImage> Images { get; set; } = new();
        public TimeSpan Elapsed { get; set; }
        public int TotalFiles { get; set; }
        public long TotalSizeBytes { get; set; }
        public double SpeedMbps { get; set; }
    }

}
