using REPO_GENERICMETHOD.DTO;
using REPO_GENERICMETHOD.Models;

namespace REPO_GENERICMETHOD.DAL.Iinterfaces
{
    
    //Interfaces can only inharit from interfaces , classes can't be inharit 
    public interface IProductRepository:IGenericRepository<Product>
    {
        Task< IEnumerable<ProductViewModel>>GetAllproduct();
        Task<Product> GetProductwithProductImage(int id);

    }
}
