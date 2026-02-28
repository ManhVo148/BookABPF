using Abp.Application.Services;
using Abp.Domain.Repositories;
using BookProject.Model;
using BookProject.Service.Account;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using System.Xml.Schema;
using BookProject.Application.Shared.Books.DTO.BookDTO;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using static System.Reflection.Metadata.BlobBuilder;
using BookProject.Application.Shared.Books.DTO.CategoryDTO;
using System.Net.WebSockets;
using Microsoft.AspNetCore.Mvc;
using BookProject.Application.Shared.Books.DTO.AuthorDTO;
using BookProject.Application.Shared.Books.DTO.PublisherDTO;

namespace BookProject.Service.ManagerBook
{
    public class ManageBookService : IApplicationService, IManageBookService
    {
        private readonly IRepository<Model.Book> _book;
 
        private readonly IMapper _mapper;
        public ManageBookService(IRepository<Model.Book> book, IMapper mapper)
        {
            _mapper = mapper;
            _book = book;
        }
        
        public async Task<CreateBookViewDto> createBook(CreateBookInput book)
        {

            Random random = new Random();

            string fileName = random.Next(1, 100000) + book.imageFile.FileName;

            string appRootPath = Directory.GetCurrentDirectory();

            var filePath = Path.Combine(appRootPath, "wwwroot", fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await book.imageFile.CopyToAsync(stream);
            }
            var newBook = new Model.Book();

            newBook.Title = book.bookTitle;
            newBook.AuthorID = book.AuthorID;
            newBook.CategoryID = (int)book.categoryID;
            newBook.image = fileName;
            newBook.ISBN = book.ISBN;
            newBook.quantity = book.quantity;
            newBook.description = book.description;
            newBook.PublisherID = book.PublisherID;
            newBook.YearPublished = book.YearPublished;
            
            await _book.InsertAsync(newBook);
            
            var bookdto= _mapper.Map<BookDTO>(newBook);

            return new CreateBookViewDto { bookDTO=bookdto};
        }
     
        public async Task<bool> deleBook(int id)
        {

            var find = await _book.GetAll().FirstOrDefaultAsync(p => p.BookID == id);
            if (find == null)
            {
                return false;
            }

            find.isDeleted = true;
             await _book.UpdateAsync(find);
            return true;
        }
    
        public async Task<EditBookViewDto> editBook(BookModel book)
        {    
            var find = await _book.GetAllIncluding(p => p.Author, p => p.Category, p => p.Publisher).FirstOrDefaultAsync(p => p.BookID == book.bookID);

            Random random = new Random();

            string fileName = random.Next(1, 100000) + book.imageFile.FileName;

            string appRootPath = Directory.GetCurrentDirectory();

            var filePath = Path.Combine(appRootPath, "wwwroot", fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await book.imageFile.CopyToAsync(stream);
            }

            find.Title = book.bookTitle;
            find.AuthorID = book.AuthorID;
            find.CategoryID = (int)book.categoryID;
            find.image = fileName;
            find.ISBN = book.ISBN;
            find.description = book.description;
            find.PublisherID = book.PublisherID;
            find.YearPublished = book.YearPublished;
            await _book.UpdateAsync(find);

            var bookdto = _mapper.Map<BookDTO>(find);
            return new EditBookViewDto { bookDTO=bookdto};
        }

        public async Task<GetBookViewDto> FindCategoryIdInBook(int id)
        {
            var find = await _book.GetAllIncluding(p => p.Category).Include(p => p.Author).Include(p => p.Publisher).FirstOrDefaultAsync(p => p.CategoryID == id);

            var bookDTO = _mapper.Map<BookDTO>(find);
            return new GetBookViewDto { BookDTO= bookDTO };

        }

        public async Task<GetBookViewDto> FindAuthorIdInBook(int id)
        {
            var find = await _book.GetAllIncluding(p => p.Category).Include(p => p.Author).Include(p => p.Publisher).FirstOrDefaultAsync(p => p.AuthorID == id);

            var bookDTO = _mapper.Map<BookDTO>(find);
            return new GetBookViewDto { BookDTO = bookDTO };
        }

        public async Task<GetBookViewDto> FindPublisherIdInBook(int id)
        {
            var find = await _book.GetAllIncluding(p => p.Category).Include(p => p.Author).Include(p => p.Publisher).FirstOrDefaultAsync(p => p.PublisherID == id);

            var bookDTO = _mapper.Map<BookDTO>(find);
            return new GetBookViewDto { BookDTO = bookDTO };
        }


        public async Task<List<GetBookViewDto>> GetAllBooks()
        {
            var books = await _book.GetAllIncluding(
                b => b.Author,
                b => b.Category,
                b => b.Publisher)
                .Where(b => !b.isDeleted) 
                .ToListAsync();

            return books.Select(b => new GetBookViewDto
            {
                BookDTO = new BookDTO
                {
                    BookID = b.BookID,
                    Title = b.Title,
                    description = b.description,
                    quantity = b.quantity,
                    image = b.image,
                    AuthorID = b.AuthorID,
                    Author = b.Author,
                    CategoryID = b.CategoryID,
                    Category = b.Category,
                    PublisherID = b.PublisherID,
                    Publisher = b.Publisher,
                    YearPublished = b.YearPublished,
                    ISBN = b.ISBN,
                    isDeleted = b.isDeleted,
                    Loans = b.Loans  
                    
                }
            }).ToList();
        }

    }
}
