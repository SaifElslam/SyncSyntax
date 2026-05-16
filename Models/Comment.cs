using System.ComponentModel.DataAnnotations;

namespace SyncSyntax.Models
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = " The Category Name is required")]
        [MaxLength(100, ErrorMessage = "CategoryName Cannot Exceed 200 Characters")]
        public string Name { get; set; }
        [DataType (DataType.Date)]
        public DateTime CommentData { get; set; } = DateTime.Now;
        [Required]
        public string Content { get; set; }
        public string UserName { get; internal set; }
    }
}
