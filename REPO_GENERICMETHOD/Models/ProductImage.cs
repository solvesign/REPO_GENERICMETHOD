using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace REPO_GENERICMETHOD.Models
{
    public class ProductImage
    {


        [Key]
       
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
        public int ProductImageID { get; set; }

        public string ProductImageUrl { get; set; }

        public int ProductId { get; set; } 

           [ForeignKey("ProductId")]

        public Product Product { get; set; }
    }
}
