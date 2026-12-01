using Microsoft.EntityFrameworkCore;
using REPO_GENERICMETHOD.DAL.Iinterfaces;
using REPO_GENERICMETHOD.DAL.IRepositories;
using REPO_GENERICMETHOD.DTO;
using REPO_GENERICMETHOD.Models;

namespace REPO_GENERICMETHOD.DAL.Repositories
{
    public class ProductRepository:GenericRepository<Product>,IProductRepository
    {
        private readonly ApplicationDbcontext _context;

        public ProductRepository(ApplicationDbcontext dbcontext): base(dbcontext)
        {

            _context = dbcontext;
        
        
        }

        public async Task<IEnumerable<ProductViewModel>> GetAllproduct()
        {
            var results =    _context.Product
           .Join (_context.Categories,
          p => p.CategoryId,
          c => c.CategoryId,
          (p, c) => new ProductViewModel
          {
              ProductId =p.ProductId,
              Tittle = p.Tittle,
              Price = p.Price,
              CategoryName = c.Name
          });

            return results.ToList();
        }
    }

    }

