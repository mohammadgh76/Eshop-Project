using Common.Application;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Shop.Api.ViewModel.Auth
{
    public class LoginViewModel
    {
        [Required]
        [MaxLength(11, ErrorMessage =ValidationMessages.InvalidPhonnumber)]
        [MinLength(11, ErrorMessage = ValidationMessages.InvalidPhonnumber)]
        public string  PhoneNumber { get; set; }

        [Required(ErrorMessage ="پسورد الزامی است")]
        [MinLength(8, ErrorMessage = "طول پسورد بایستی بیش از 6 کاراکتر باشد")]

        public string Password { get; set; }
    }

    public class RegisterViewModel
    {
        [Required]
        [MaxLength(11, ErrorMessage = ValidationMessages.InvalidPhonnumber)]
        [MinLength(11, ErrorMessage = ValidationMessages.InvalidPhonnumber)]
        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        [Required(ErrorMessage = "پسورد الزامی است")]
        [MinLength(8,ErrorMessage ="طول پسورد بایستی بیش از 6 کاراکتر باشد")]
        public string Password { get; set; }

        [Required(ErrorMessage = "پسورد الزامی است")]
        [MinLength(8, ErrorMessage = "طول پسورد بایستی بیش از 6 کاراکتر باشد")]
        [Compare(nameof(Password), ErrorMessage ="تکرار پسورد بایستی با پسورد برابر باشد.")]
        public string RePassword { get; set; }
    }
}
