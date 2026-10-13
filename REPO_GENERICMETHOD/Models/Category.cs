using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REPO_GENERICMETHOD.Models
{
    [Index (nameof(Name), IsUnique = true)]
    public class Category
    {
        
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CategoryId { get; set; }

        public string Name { get; set; }
        
        [StringLength(50)]
        public string Description { get; set; }
    }
}
