using REPO_GENERICMETHOD.DAL.Iinterfaces;
using REPO_GENERICMETHOD.DAL.IRepositories;
using REPO_GENERICMETHOD.Models;

namespace REPO_GENERICMETHOD.DAL.Repositories
{
    public class ProductRepository:GenericRepository<Product>,IProductRepository
    {

        public ProductRepository(ApplicationDbcontext dbcontext): base(dbcontext)
        {
        
        
        }
    }
}
