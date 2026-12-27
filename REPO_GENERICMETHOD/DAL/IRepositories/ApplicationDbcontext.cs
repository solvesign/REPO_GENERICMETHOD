using Microsoft.EntityFrameworkCore;
using REPO_GENERICMETHOD.Models;

namespace REPO_GENERICMETHOD.DAL.IRepositories
{
    public class ApplicationDbcontext : DbContext
    {
        public ApplicationDbcontext(DbContextOptions<ApplicationDbcontext> options) : base(options)
        {



        }



        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<REPO_GENERICMETHOD.Models.ShoppingCart> ShoppingCart { get; set; } = default!;
        

    };
}


