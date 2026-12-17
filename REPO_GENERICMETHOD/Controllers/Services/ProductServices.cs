using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using REPO_GENERICMETHOD.Controllers.IService;
using REPO_GENERICMETHOD.DAL.Iinterfaces;
using REPO_GENERICMETHOD.DAL.IRepositories;
using REPO_GENERICMETHOD.DTO;
using REPO_GENERICMETHOD.Models;
namespace REPO_GENERICMETHOD.Controllers.Services
{
    public class ProductServices : IProductServices
    {

        private readonly IUnitofWork _unitofWork;

        private readonly ICategoryServices _categoryServices;


        public ProductServices(IUnitofWork unitofWork, ICategoryServices categoryServices)
        {
            _unitofWork = unitofWork;
            _categoryServices = categoryServices;
        }

        public async Task<bool> Addproduct(Product product)
        {
            if (product != null)
            {
                await _unitofWork._productRepository.Add(product);

                var res = _unitofWork.Save();

                if (res > 0)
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

        public bool Deleteproduct(Product product)
        {


            if (product != null)
            {
                _unitofWork._productRepository.Delete(product);

                _unitofWork.Save();

                return true;
            }

            return false;


        }


        public async Task<IEnumerable<Product>> GetAllproduct()
        {

            var res = await _unitofWork._productRepository.GetAll();

            return (res);
        }


        public async Task<Product> GetProductByID(int Id)
        {
            if (Id > 0)
            {
                var res = await _unitofWork._productRepository.GetProductwithProductImage(Id); 

                
                return res;
            }


            return null;


        }

        public async Task<bool> Updateproduct(Product product)
        {

            if (product != null)
            {
                var res = await _unitofWork._productRepository.GetById(product.ProductId);

                if (res != null)
                {
                    res.ProductId = product.ProductId;
                    res.Tittle = product.Tittle;
                    res.Description = product.Description;
                    res.Price = product.Price;
                    res.CategoryId = product.CategoryId;

                    _unitofWork.Save();


                    return true;



                }
            }

            return false;
        }

    }
  }

