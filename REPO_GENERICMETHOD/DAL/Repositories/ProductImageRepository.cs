using REPO_GENERICMETHOD.DAL.IRepositories;
using REPO_GENERICMETHOD.Models;

namespace REPO_GENERICMETHOD.DAL.Repositories
{
    public class ProductImageRepository : GenericRepository<ProductImage>,IProductImageRepository
    {
        private readonly ApplicationDbcontext _dbcontext;

        public ProductImageRepository(ApplicationDbcontext dbcontext) : base(dbcontext)
        {
                        
            _dbcontext = dbcontext;
        }
    }
}
