using Abp.Application.Services.Dto;
using Abp.Domain.Entities;
using BookProject.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Application.Shared.Books.DTO.BookDTO
{
    public class BookDTO : EntityDto
    {
        public int BookID { get; set; }

        public string Title { get; set; }

        public string? description { get; set; }

        public int quantity { get; set; }

        public string? image { get; set; }

        public int AuthorID { get; set; }
        public Author Author { get; set; }

        public int CategoryID { get; set; }

        public Category Category { get; set; }

        public int PublisherID { get; set; }
        public Publisher Publisher { get; set; }

        public int YearPublished { get; set; }

        public ICollection<Loan> Loans { get; set; }

        public string ISBN { get; set; }

        public bool isDeleted { get; set; }
    }
}
