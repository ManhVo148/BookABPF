using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Application.Shared.Books.DTO.AuthorDTO
{
    public class EditAuthorInput
    {
        public int AuthorID { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên tác giả")]
        [Display(Name = "Tên tác giả")]
        public string AuthorName { get; set; }
    }
}
