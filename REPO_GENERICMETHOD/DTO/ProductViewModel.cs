using REPO_GENERICMETHOD.Models;

namespace REPO_GENERICMETHOD.DTO
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }

        public string Tittle { get; set; }

        public double Price { get; set; }

        public string CategoryName { get; set; }

        
        public List<ProductImage> ProductImages { get; set; }



    }
}
