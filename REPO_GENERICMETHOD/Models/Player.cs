using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace REPO_GENERICMETHOD.Models
{
    [Index(nameof(Player_Name), IsUnique = true)]
    public class Player
    {
        
        
            [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int PlayerID {  get; set; }

        [Required]

        [StringLength(50)]

        public string Player_Name { get; set; }
        [Required]
        public int Player_Age { get; set; }
        [Required]
        [StringLength(50)]
        public string Player_Lavel { get; set; }
       
    }
}
