using System.ComponentModel.DataAnnotations;

namespace UveraPortal.Dev.ViewModels
{
    public class ForgetPasswordViewModel
    {
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = null!;
    }
}
