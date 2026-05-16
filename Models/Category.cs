using System.ComponentModel.DataAnnotations;

namespace SyncSyntax.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required (ErrorMessage=" The Category Name is required")]
        [MaxLength(100,ErrorMessage="CategoryName Cannot Exceed 200 Characters")]

        public string Name { get; set; }

        public string Description { get; set; }
        public ICollection<Post> posts { get; set; }
    }
}
