using Abp.Application.Services.Dto;
using BookProject.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Application.Shared.Books.DTO.CategoryDTO
{
    public class CategoryDTO: EntityDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        public ICollection<Book> Books { get; set; }
 
        public bool isDeleted { get; set; }
    }
}
