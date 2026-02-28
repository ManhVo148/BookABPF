using Abp.Application.Services;
using Abp.Domain.Repositories;
using AutoMapper;
using AutoMapper.Execution;
using BookProject.Application.Shared.Books.DTO.BookDTO;
using BookProject.Application.Shared.Books.DTO.LoanDTO;
using BookProject.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using static System.Reflection.Metadata.BlobBuilder;

namespace BookProject.Service.Book
{
    public class BookService : IApplicationService, IBookService
    {
        private readonly IRepository<Model.Book> _book;
        private readonly IRepository<Model.Member> _member;
        private readonly IRepository<Model.Loan> _loan;
        private readonly IMapper _mapper;


        public BookService(IRepository<Model.Book> book, IRepository<Model.Member> member,
            IRepository<Model.Loan> loan, IMapper mapper
            )
        {
                                                                      
            _book = book;
            _member = member;
            _loan = loan;
            _mapper = mapper;
        }
        public async Task<IEnumerable<GetBookViewDto>> listSelectBook()
        {
            var books = await _book.GetAll().Where(p => p.isDeleted == false).ToArrayAsync();
            var bookDtos = _mapper.Map<IEnumerable<BookDTO>>(books);

            var getBookViewDtos = bookDtos.Select(bookDto => new GetBookViewDto { BookDTO = bookDto }).ToList();

            return getBookViewDtos;
        }

        public async Task<GetBookViewDto> getBookById(int id)
        {

            var book = await _book.GetAllIncluding(p => p.Author, p => p.Category, p => p.Publisher)
                    .FirstOrDefaultAsync(p => p.BookID == id);

            if (book == null)
            {
                return null;
            }

            var bookDto = _mapper.Map<BookDTO>(book);
            return new GetBookViewDto { BookDTO = bookDto};
        }

        public async Task<PaginatedList<listbookPaginatedViewDto>> listBookPaginated(string sortOrder, string currentFilter, string searchString, int? pageNumber, int? id)
        {
            var books = _book.GetAllIncluding(b => b.Category, b => b.Publisher, p => p.Author).Where(p => p.isDeleted == false);
            
            if (!String.IsNullOrEmpty(searchString))
            {
                books = books.Where(s => s.Title.Contains(searchString) || s.Author.AuthorName.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    books = books.OrderByDescending(s => s.YearPublished);
                    break;
                case "Date":
                    books = books.OrderBy(s => s.Title);
                    break;
                case "date_desc":
                    books = books.OrderByDescending(s => s.Title);
                    break;
                default:
                    books = books.OrderBy(s => s.YearPublished);
                    break;
            }

            if (id != null)
            {
                books = books.Where(p => p.CategoryID == id);
            }

            int pageSize = 15;
            var paginatedBooks = await PaginatedList<Model.Book>.CreateAsync(books, pageNumber ?? 1, pageSize);
            var listbookPaginatedViewDtos = paginatedBooks.Select(book => new listbookPaginatedViewDto
            {
                bookDTO = _mapper.Map<BookDTO>(book)
            }).ToList();

            return new PaginatedList<listbookPaginatedViewDto>(
                listbookPaginatedViewDtos,
                paginatedBooks.Count,
                paginatedBooks.PageIndex,
                pageSize);
        }

        public async Task<CreateSVLoanViewDto> createSVLoan(CreateSVLoanInput input, int bookId, int userId)
        {
            var check = await _book.GetAllIncluding(p => p.Category).Include(p => p.Author).Include(p => p.Publisher).FirstOrDefaultAsync(p => p.BookID == bookId);
            var checkuser = await _member.FirstOrDefaultAsync(p => p.MemberID == userId);

            input.BookID = bookId;
            input.MemberID = userId;
            input.acceptLoan = false;
            input.status = false;


            if (check == null)
            {
                return null;
            }

            if (check.quantity <= 0)
            {
                return null;
            }

            var loans = _mapper.Map<Loan>(input);

            await _loan.InsertAsync(loans);

            var svloanDto = _mapper.Map<LoanDTO>(loans);
            return new CreateSVLoanViewDto { loanDTO=svloanDto};

        }


        public async Task<PaginatedList<ListLoanPaginatedViewDto>> listSVLoanBookPaginated(string sortOrder, string currentFilter, string searchString, int? pageNumber, int? userid)
        {
            var loans = _loan.GetAllIncluding(b => b.Book, p=>p.Book.Author, p=>p.Book.Category).Where(p=>p.MemberID==userid);

            if (!String.IsNullOrEmpty(searchString))
            {
                loans = loans.Where(s => s.Book.Title.Contains(searchString) || s.Book.Author.AuthorName.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    loans = loans.OrderByDescending(s => s.ReturnDate);
                    break;
                case "Date":
                    loans = loans.OrderBy(s => s.LoanDate);
                    break;
                case "date_desc":
                    loans = loans.OrderByDescending(s => s.LoanDate);
                    break;
                default:
                    loans = loans.OrderBy(s => s.ReturnDate);
                    break;
            }

            int pageSize = 15;
            var loanDtos = loans.Select(b => new ListLoanPaginatedViewDto
            {
                loanDTO = _mapper.Map<LoanDTO>(b)
            });

            var paginatedList = await PaginatedList<ListLoanPaginatedViewDto>.CreateAsync(loanDtos, pageNumber ?? 1, pageSize);

            return paginatedList;
        }

        public async Task<int> sumBook()
        {
            return _book.GetAllIncluding().Where(p => p.isDeleted == false).Sum(p => p.quantity);
        }
    }
}
