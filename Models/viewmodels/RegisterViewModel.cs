using System.ComponentModel.DataAnnotations;

namespace SyncSyntax.Models.viewmodels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage ="Email must be in proper format")]
        public string Email { get; set; }
        [Required(ErrorMessage ="Password is required")]
        [DataType(DataType.Password)]
        public string password { get; set; }
        [Compare("password",ErrorMessage ="Password must match the confirmedPassword")]
        public string ConfirmPassword { get; set; }
    }
}
