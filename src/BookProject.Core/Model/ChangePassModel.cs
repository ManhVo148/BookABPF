using System.ComponentModel.DataAnnotations;

namespace BookProject.Models
{
    public class ChangePassModel
    {
      
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu cũ")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{8,}$", ErrorMessage = "Mậu khẩu phải ít nhất 8 kí tự và ít nhất một chữ cái và một chữ số")]

        public string oldPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu mới")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{8,}$", ErrorMessage = "Mậu khẩu phải ít nhất 8 kí tự và ít nhất một chữ cái và một chữ số")]

        public string newPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Xác nhận mật khẩu")]
        [Compare("newPassword", ErrorMessage = "Mật khẩu không giống")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{8,}$", ErrorMessage = "Mậu khẩu phải ít nhất 8 kí tự và ít nhất một chữ cái và một chữ số")]

        public string ConfirmPassword { get; set; }
    }
}
