using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Application.Shared.Books.DTO.LoanDTO
{
    public class EditLoanInput
    {
        public int LoanID { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn sách")]
        [Display(Name = "Mã sách")]
        public int BookID { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập mã người dùng")]
        [Display(Name = "Mã người dùng")]
        public int MemberID { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn ngày mượn")]
        [Display(Name = "Ngày mượn")]
        public DateTime LoanDate { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn ngày trả")]
        [Display(Name = "Ngày trả")]
        public DateTime? ReturnDate { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn trạng thái")]
        [Display(Name = "Số điện thoại")]
        public bool status { get; set; }
    }
}
