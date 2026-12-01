using REPO_GENERICMETHOD.Controllers.IService;
using REPO_GENERICMETHOD.DAL.Iinterfaces;
using REPO_GENERICMETHOD.Models;

namespace REPO_GENERICMETHOD.Controllers.Services
{

    public class ProductImageServices : IProductImageServices
    {
        public IUnitofWork _unitofWork;

        public ProductImageServices(IUnitofWork unitofWork)
        {
            _unitofWork = unitofWork;
        }
        public async Task<bool> CreateProductImages(ProductImage productImages)
        {
            if (productImages != null)
            {
                await _unitofWork._productImageRepository.Add(productImages);
                var result = _unitofWork.Save();

                if (result > 0)
                {

                    return true;
                }
                else
                {
                    return false;
                }




            }
            return false;






        }

        public async Task<bool> DeleteProductImages(int productImageId)
        {

            var productImage = await _unitofWork._productImageRepository.GetById(productImageId);

            if (productImage != null)
            {
                await _unitofWork._productImageRepository.Delete(productImage);
                var result = _unitofWork.Save();
                if (result > 0)
                {
                    return true;
                }

                else
                {
                    return false;
                }



            }
            return false;

        }

        public async Task<bool> UpdateProductImages(ProductImage productImages)
        {
            if (productImages != null)
            {
                var results = await _unitofWork._productImageRepository.GetById(productImages.ProductId);

                if (results != null)
                {
                    results.ProductId = productImages.ProductId;
                    results.ProductImageUrl = productImages.ProductImageUrl;
                    _unitofWork._productImageRepository.Update(results);
                    var result = _unitofWork.Save();
                    if (result > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }


                }



            }
            return false;
        }
    }
}
