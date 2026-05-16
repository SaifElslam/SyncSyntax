using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SyncSyntax.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage="The title is required")]
        [MaxLength(400,ErrorMessage ="the title cant exceed 200 characters")]
        public string Title { get; set; }
        [Required(ErrorMessage = "The Content is required")]
        public string Content { get; set; }
        [Required(ErrorMessage = "The Author is Required")]
        [MaxLength(400, ErrorMessage = "the Name cant exceed 100 characters")]

        public string Author { get; set; }

        public int myProperty { get; set; }
        [ValidateNever]
        public string FeatureImagePath { get; set; }

        [DataType(DataType.Date)]
        public DateTime publishDate { get; set; } = DateTime.Now;
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        [ValidateNever]
        public Category Category { get; set; }
        public ICollection<Comment> Comments { get; set; }

        internal object FirstOrDefult(Func<object, bool> value)
        {
            throw new NotImplementedException();
        }
    }
}
