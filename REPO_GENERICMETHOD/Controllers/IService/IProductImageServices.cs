using REPO_GENERICMETHOD.Models;

namespace REPO_GENERICMETHOD.Controllers.IService
{
    public interface IProductImageServices
    {
       Task <bool> CreateProductImages(ProductImage productImages);
        Task<bool> UpdateProductImages(ProductImage productImages);
        Task<bool> DeleteProductImages(int productImageId);
    }
}

