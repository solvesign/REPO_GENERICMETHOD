using REPO_GENERICMETHOD.DAL.Iinterfaces;
using REPO_GENERICMETHOD.DAL.IRepositories;

namespace REPO_GENERICMETHOD.DAL.Repositories
{
    public class UnitofWork : IUnitofWork
    {
        
        

        public ICategoryRepository _categoryRepository { get; }
        public IProductRepository _productRepository { get; }

        private readonly ApplicationDbcontext _Dbcontext;
        public UnitofWork(ApplicationDbcontext dbcontext, 
            
            ICategoryRepository categoryRepository, IProductRepository productRepository)

        
        {
            _Dbcontext = dbcontext;
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }

      

        public void Dispose()
        {
            _Dbcontext.Dispose();
        }

        public int Save()
        {
           return _Dbcontext.SaveChanges();
           
        }
    }
}
