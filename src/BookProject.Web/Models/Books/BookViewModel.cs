using BookProject.Application.Shared.Books.DTO.AuthorDTO;
using BookProject.Application.Shared.Books.DTO.BookDTO;
using BookProject.Application.Shared.Books.DTO.CategoryDTO;
using BookProject.Application.Shared.Books.DTO.PublisherDTO;
using BookProject.Model;
using System.Collections.Generic;

namespace BookProject.Web.Models.Books
{
    public class BookViewModel
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public CategoryDTO Category { get; set; }
        public AuthorDTO Author { get; set; }
        public PublisherDTO Publisher { get; set; }
        public string image { get; set; }
        public string ISBN { get; set; }
        public int Quantity { get; set; }
        public int YearPublished { get; set; }
    }
}
