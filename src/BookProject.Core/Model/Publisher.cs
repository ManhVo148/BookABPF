using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Model
{
    public class Publisher: Entity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PublisherId { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên nhà xuất bản")]
        [Display(Name = "Tên nhà xuất bản")]
        public string PublisherName { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ nhà xuất bản")]
        [Display(Name = "Địa chỉ nhà xuất bản")]
        public string PublisherAdress { get; set; }

        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Số điện thoại không hợp lệ")]
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại nhà xuất bản")]
        [Display(Name = "Số điện thoại nhà xuất bản")]
        [MaxLength(10, ErrorMessage = "Tối đa chỉ được 10 kí tự")]
        public string PublisherPhone { get; set; }

        public ICollection<Book> Books { get; set; }

        [AllowNull]
        public bool isDeleted { get; set; }
    }
}
