using Abp.Application.Services.Dto;
using BookProject.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Application.Shared.Books.DTO.AuthorDTO
{
    public class AuthorDTO: EntityDto
    {
        public int AuthorId { get; set; }
        public string AuthorName { get; set; }
        public ICollection<Book> Books { get; set; }

        public bool isDeleted { get; set; }
    }
}
