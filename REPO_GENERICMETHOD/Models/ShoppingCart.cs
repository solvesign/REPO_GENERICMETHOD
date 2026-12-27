using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace REPO_GENERICMETHOD.Models
{
    public class ShoppingCart
    {
        public int ShoppingcartId { get; set; }

        public int ProductId { get; set; }

        [ForeignKey("ProductId")]

        public Product Product { get; set; }

        public string UserId { get; set; }

        public int count { get; set; }

        public double Price { get; set; }

    }
}
