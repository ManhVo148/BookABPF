using BookProject.Model;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Application.Shared.Books.DTO.BookDTO
{
    public class CreateBookInput
    {
        public string? bookTitle { get; set; }

        public string? description { get; set; }

        public int quantity { get; set; }
        public IFormFile imageFile { get; set; }


        public int AuthorID { get; set; }

        public int? categoryID { get; set; }

        public int PublisherID { get; set; }
        public int YearPublished { get; set; }


        public string ISBN { get; set; }
    }
}
