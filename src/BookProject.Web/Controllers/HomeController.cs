
using AutoMapper.Execution;
using BookProject.Application.Shared.Books.DTO.AuthorDTO;
using BookProject.Application.Shared.Books.DTO.BookDTO;
using BookProject.Application.Shared.Books.DTO.CategoryDTO;
using BookProject.Application.Shared.Books.DTO.LoanDTO;
using BookProject.Application.Shared.Books.DTO.PublisherDTO;
using BookProject.Model;

using BookProject.Service.Book;

using BookProject.Service.ManagerLoan;
using BookProject.Service.ManagerMember;
using BookProject.Web.Models.Books;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NUglify.Helpers;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace BookProject.Web.Controllers
{
    public class HomeController : BookProjectControllerBase
    {
        private readonly IBookService _bookService;
        private readonly IManageLoanService _manageLoanService;
        private readonly IMemberService _memberService;
        public HomeController(IBookService bookService, IMemberService memberService,IManageLoanService manageLoanService
           )
        {
            _bookService = bookService;
            _manageLoanService = manageLoanService;
            _memberService = memberService;
        }

        [Route("/")]
        [HttpGet]
        public ActionResult Index()
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Thủ thư")
            {
                return RedirectToAction("index", "Admin");
            }
            return View();
        }


        [Route("Home/listBook")]
        [HttpGet]
        public async Task<IActionResult> listBook(string sortOrder, string currentFilter, string searchString, int? pageNumber, int? id)
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Thủ thư")
            {
                return RedirectToAction("index", "Admin");
            }

            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";

            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;


            var books = await _bookService.listBookPaginated(sortOrder, currentFilter, searchString, pageNumber, id);
            return View(books);
        }
        [Route("Home/detailBook/{id}")]
        [HttpGet]
        public async Task<IActionResult> detailBook(int id)
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Thủ thư")
            {
                return RedirectToAction("index", "Admin");
            }

            HttpContext.Session.SetString("tempBookId", id.ToString());
            var find = await _bookService.getBookById(id);
            if (find == null)
            {
                TempData["Message"] = "Sách không tồn tại";
                return RedirectToAction("listBook", "home");
            }

            var book = new BookViewModel
            {
                Title = find.BookDTO.Title,
                Description = find.BookDTO.description,
                Category = new CategoryDTO { CategoryName = find.BookDTO.Category.CategoryName },
                Author = new AuthorDTO { AuthorName = find.BookDTO.Author.AuthorName },
                Publisher = new PublisherDTO { PublisherName = find.BookDTO.Publisher.PublisherName },
                ISBN = find.BookDTO.ISBN,
                Quantity = find.BookDTO.quantity,
                YearPublished = find.BookDTO.YearPublished,
                image=find.BookDTO.image
            };
            return View(book);
        }

        [Route("Home/svLoanBook")]
        [HttpPost]
        public async Task<IActionResult> svLoanBook(DateTime loanDate, DateTime returnDate)
        {
            var bookId = HttpContext.Session.GetString("tempBookId");
            var userId = HttpContext.Session.GetString("userID");
            var login = HttpContext.Session.GetString("LoginSuccess");
            if (login == "true")
            {
                var checkbook = await _bookService.getBookById(Int32.Parse(bookId));

                var checkuser = await _memberService.getMemberById(Int32.Parse(userId));

                if (loanDate > returnDate)
                {
                    TempData["Message"] = "Ngày trả Không thể nhỏ hơn ngày mượn";
                    return RedirectToAction("detailBook", "Home", new { id = bookId });
                }

                if (checkuser.memberDTO.quantityLoan == 5)
                {
                    TempData["Message"] = "Người dùng đã mượn tối đa 5 quyến sảch";
                    return RedirectToAction("detailBook", "Home", new { id = bookId });
                }

                if (checkbook.BookDTO.quantity == 0)
                {
                    TempData["Message"] = "Sách này đã hết";
                    return RedirectToAction("detailBook", "Home", new { id = bookId });
                }

                var loans = new CreateSVLoanInput();
                loans.LoanDate = loanDate;
                loans.ReturnDate = returnDate;
                var newLoan = await _bookService.createSVLoan(loans, Int32.Parse(bookId), Int32.Parse(userId));
                if (newLoan.loanDTO != null)
                {
                    TempData["Message"] = "Đã gửi yêu cầu mượn sách, vui lòng chờ duyệt";
                    return RedirectToAction("detailBook", "Home", new { id = bookId });
                }
                return RedirectToAction("detailBook", "Home", new { id = bookId });
            }
            TempData["Message"] = "Vui lòng đăng nhập để mượn sách";
            return RedirectToAction("detailBook", "Home", new { id = bookId });
        }
        [Route("Home/listloanbook")]
        [HttpGet]
        public async Task<IActionResult> listloanBook(string sortOrder, string currentFilter, string searchString, int? pageNumber)
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Thủ thư")
            {
                return RedirectToAction("index", "Admin");
            }

            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";
            var userId = HttpContext.Session.GetString("userID");

            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;

                var loans = await _bookService.listSVLoanBookPaginated(sortOrder, currentFilter, searchString, pageNumber, Int32.Parse(userId));
            if (loans.Count() == 0)
            {
                TempData["error"] = "Chưa mượn sách nào";

            }

            return View(loans);
        }
    }
}

