using REPO_GENERICMETHOD.Controllers.IService;
using REPO_GENERICMETHOD.DAL.IRepositories;

namespace REPO_GENERICMETHOD.DAL.Iinterfaces
{
    public interface IUnitofWork :IDisposable
    {
        
        
        
        ICategoryRepository _categoryRepository { get; }
        IProductRepository _productRepository { get; }
        IProductImageRepository _productImageRepository { get; }
        //IProductServices _productServices { get; }
        int Save();

    }

    
}
