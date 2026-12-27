using Microsoft.EntityFrameworkCore;
using REPO_GENERICMETHOD.DAL.Iinterfaces;
using REPO_GENERICMETHOD.DAL.IRepositories;
using REPO_GENERICMETHOD.DTO;
using REPO_GENERICMETHOD.Models;

namespace REPO_GENERICMETHOD.DAL.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private readonly ApplicationDbcontext _context;

        public ProductRepository(ApplicationDbcontext dbcontext) : base(dbcontext)
        {

            _context = dbcontext;


        }

        //annonimous type is a type that is defined without a name,
        //and it is used to create objects that have properties but do not have a specific class definition.
        //In C#, anonymous types are created using the new keyword followed by an object initializer,
        //which defines the properties of the object.
        //The properties of an anonymous type are read-only and cannot be modified after the object is created.
        public async Task<IEnumerable<ProductViewModel>> GetAllproduct()
        {
            var results = _context.Product
           .Join(_context.Categories,
          p => p.CategoryId,
          c => c.CategoryId,
          (p, c) => new ProductViewModel  // this is a named type, not an anonymous type.
                                          // It is a class that has been defined elsewhere in the codebase.
          {
              ProductId = p.ProductId,
              Tittle = p.Tittle,
              Price = p.Price,
              CategoryName = c.CategoryName

          });

            return results.ToList();
        }

        //Lazy loading is a design pattern commonly used in programming to defer the initialization of an object until it is actually needed.(it's loaded on demand)

        //First OrDefault is a method in LINQ (Language Integrated Query) that returns the first element of a sequence that satisfies a specified condition, or a default value if no such element is found. It is commonly used to retrieve a single item from a collection based on a specific criterion.
        //(it's not through the null exception if the element is not found, it returns the default value for the type)
        public async Task<Product> GetProductwithProductImage(int id)
        {
            var getproductwithImage = await _context.Product.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.ProductId == id);


            return getproductwithImage;
        }

    }
}

