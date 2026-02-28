using BookProject.Application.Shared.Books.DTO.AuthorDTO;
using BookProject.Application.Shared.Books.DTO.CategoryDTO;
using BookProject.Application.Shared.Books.DTO.PublisherDTO;

namespace BookProject.Web.Models.Books
{
    public class BookDatatableModel
    {
        public int BookID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public int AuthorID { get; set; }
        public string AuthorName { get; set; }
        public int PublisherID { get; set; }
        public string PublisherName { get; set; }
        public string image { get; set; }
        public string ISBN { get; set; }
        public int Quantity { get; set; }
        public int YearPublished { get; set; }
    }
}
