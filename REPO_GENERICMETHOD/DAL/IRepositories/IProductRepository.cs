using REPO_GENERICMETHOD.DTO;
using REPO_GENERICMETHOD.Models;

namespace REPO_GENERICMETHOD.DAL.Iinterfaces
{
    public interface IProductRepository:IGenericRepository<Product>
    {
         Task<IEnumerable<ProductViewModel>> GetAllproduct();


    }
}
