using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace UveraPortal.Dev.ViewModels
{
    public class SignUpViewModel
    {
        [Required]
        public string FirstName { get; set; } = null!;
        [Required]
        public string LastName { get; set; } = null!;
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = null!;
        [Required]
        public string PhoneNumber { get; set; } = null!;
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
        [DataType(DataType.Password)]

        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = null!;

        public string UserType { get; set; } = null!;

    }
}
