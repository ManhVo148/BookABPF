using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Application.Shared.Books.DTO.AuthorDTO
{
    public class CreateAuthorInput
    {
        [Required(ErrorMessage = "Vui lòng nhập thể loại")]
        [Display(Name = "Thể loại")]
        public string AuthorName { get; set; }
    }
}
