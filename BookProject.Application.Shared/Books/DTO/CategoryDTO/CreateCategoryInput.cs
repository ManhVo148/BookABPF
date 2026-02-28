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
    public class CreateCategoryInput
    {
        public string CategoryName { get; set; }

        [AllowNull]
        public bool isDeleted { get; set; }
    }
}
