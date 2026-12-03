using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REPO_GENERICMETHOD.Models
{
    [Index (nameof(CategoryName), IsUnique = true)] // using to avoid duplicate naming 
    public class Category
    {
        
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }
        
        [StringLength(50)]
        public string Description { get; set; }
    }
}
