using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace REPO_GENERICMETHOD.Models
{
    public class Product
    {
        [Key]
       
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId {  get; set; }

        public string Tittle { get; set; }

        public string Description { get; set; }

        public double Price { get; set; }

         public int CategoryId { get; set; }
        
        [ForeignKey("Id")]
        public Category category { get; set; }

        public string ImageUrl { get; set; }
            

            



        


    }
}
