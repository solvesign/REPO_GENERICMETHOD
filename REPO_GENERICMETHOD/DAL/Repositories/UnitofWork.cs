using REPO_GENERICMETHOD.Controllers.IService;
using REPO_GENERICMETHOD.DAL.Iinterfaces;
using REPO_GENERICMETHOD.DAL.IRepositories;

namespace REPO_GENERICMETHOD.DAL.Repositories
{
    public class UnitofWork : IUnitofWork
    {
        
        

        public ICategoryRepository _categoryRepository { get; }
        public IProductRepository _productRepository { get; }
        public IProductImageRepository _productImageRepository { get; }
        //public IProductServices _productServices { get; }

        private readonly ApplicationDbcontext _Dbcontext;
        public UnitofWork(ApplicationDbcontext dbcontext, 
            
            ICategoryRepository categoryRepository, IProductRepository productRepository,IProductImageRepository
            imageRepository)

        
        {
            _Dbcontext = dbcontext;
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
            _productImageRepository = imageRepository;
            //_productServices = productServices;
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
