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
        [Required]
        public string Tittle { get; set; }
        [Required]
        [MaxLength(50)]
        [MinLength(5)]
        public string Description { get; set; }
      
        public double Price { get; set; }
        [Required]
        public int CategoryId { get; set; }
        
        [ForeignKey("CategoryId")]
        public Category Categories { get; set; }

       
        public string ImageUrl { get; set; }
            

            



        


    }
}
