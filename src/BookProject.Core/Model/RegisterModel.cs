using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Model
{
    public class RegisterModel
    {
        [Required(ErrorMessage = "Họ người dùng trống")]
        [Display(Name = "Họ")]
        [MaxLength(16, ErrorMessage = "Tối đa chỉ được 16 kí tự")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Tên người dùng trống")]
        [Display(Name = "Tên")]
        [MaxLength(16, ErrorMessage = "Tối đa chỉ được 16 kí tự")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Vui lòng nhập đúng định dạng email")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Số điện thoại không hợp lệ")]
        [MaxLength(10, ErrorMessage = "Tối đa chỉ được 10 kí tự")]
        [Display(Name = "Số điện thoại")]
        public string phone { get; set; }

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{8,}$", ErrorMessage = "Mậu khẩu phải ít nhất 8 kí tự và ít nhất một chữ cái và một chữ số")]

        public string Password { get; set; }

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
        [DataType(DataType.Password)]
        [Display(Name = "Xác nhận mật khẩu")]
        [Compare("Password", ErrorMessage = "Mật khẩu không giống")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{8,}$", ErrorMessage = "Mậu khẩu phải ít nhất 8 kí tự và ít nhất một chữ cái và một chữ số")]

        public string ConfirmPassword { get; set; }
    }
}
