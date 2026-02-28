using BookProject.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Application.Shared.Books.DTO.PublisherDTO
{
    public class EditPublisherInput
    {
        public int PublisherId { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên nhà xuất bản")]
        [Display(Name = "Tên nhà xuất bản")]
        public string PublisherName { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên địa chỉ")]
        [Display(Name = "Địa chỉ")]
        public string PublisherAddress { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Display(Name = "Số điện thoại")]
        [Phone]
        [MaxLength(11, ErrorMessage = "Tối đa chỉ được 11 số")]
        public string PublisherPhone { get; set; }

    }
}
