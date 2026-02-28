using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Domain.Entities;

namespace BookProject.Model
{
    public class Loan: Entity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LoanID { get; set; }
        
        [Required(ErrorMessage = "Vui lòng chọn sách")]
        [Display(Name = "Mã sách")]
        public int BookID { get; set; }
        [ForeignKey("BookID")]

        public Book Book { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã người dùng")]
        [Display(Name = "Mã người dùng")]
        public int MemberID { get; set; }
        [ForeignKey("MemberID")]
        public Member Member { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày mượn")]
        [Display(Name = "Ngày mượn")]
        public DateTime LoanDate { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày trả ")]
        [Display(Name = "Ngày trả")]
        public DateTime? ReturnDate { get; set; }
        [Required]
        public bool status { get; set; }
        [Required]
        public bool acceptLoan { get; set; }

    }
}
