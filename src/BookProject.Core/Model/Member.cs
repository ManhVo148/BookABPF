using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System.Diagnostics.CodeAnalysis;

namespace BookProject.Model
{
    public class Member: Entity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MemberID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ")]
        [Display(Name = "Họ")]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [Display(Name = "Tên")]
        [StringLength(50)]
        public string LastName { get; set; }


        [Display(Name = "Số lượng sách mượn")]
        [AllowNull]
        public int quantityLoan { get; set; }

        [StringLength(255)]
        public string Address { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Display(Name = "Số điện thoại")]
        [Phone]
        [MaxLength(11, ErrorMessage = "Tối đa chỉ được 11 số")]
        public string Phone { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [Display(Name = "Mật khẩu")]
        public string password { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn quyền hạn")]
        [Display(Name = "Quyền hạn")]
        public int MemberRoleID { get; set; }
        [ForeignKey("MemberRoleID")]
        public MemberRole MemberRole { get; set; }

        public ICollection<Loan> Loans { get; set; }

        [AllowNull]
        public bool isDeleted { get; set; }
    }
}
