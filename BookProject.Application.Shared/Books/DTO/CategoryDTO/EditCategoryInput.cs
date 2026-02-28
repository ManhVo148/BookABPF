using BookProject.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Application.Shared.Books.DTO.CategoryDTO
{
    public class EditCategoryInput
    {
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập thể loại")]
        [Display(Name = "Tên thể loại")]
        public string CategoryName { get; set; }

    }
}
