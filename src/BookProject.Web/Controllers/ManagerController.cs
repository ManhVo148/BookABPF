using Abp.Domain.Repositories;
using BookProject.Model;
using BookProject.Service.ManagerAuthor;
using BookProject.Service.ManagerBook;
using BookProject.Service.ManagerCategory;
using BookProject.Service.ManagerMember;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System;
using System.Threading.Tasks;
using BookProject.Service.ManagerLoan;
using BookProject.Service.ManagePublisher;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis.Operations;
using System.Text.Json;
using BookProject.Service.logAction;
using System.Data;
using log4net;
using Humanizer;
using System.Net;
using Microsoft.EntityFrameworkCore;
using BookProject.Service.Book;
using System.ComponentModel.DataAnnotations;
using BookProject.Application.Shared.Books.DTO.CategoryDTO;
using BookProject.Application.Shared.Books.DTO.BookDTO;
using BookProject.Application.Shared.Books.DTO.AuthorDTO;
using BookProject.Application.Shared.Books.DTO.PublisherDTO;
using BookProject.Application.Shared.Books.DTO.MemberDTO;
using BookProject.Application.Shared.Books.DTO.LoanDTO;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using BookProject.Web.Models.Categories;
using BookProject.Web.Models.Books;
using BookProject.Web.Models.Authors;
using BookProject.Web.Models.Publishers;
using BookProject.Web.Models.Member;
using BookProject.Web.Models.NewFolder;
using BookProject.Web.Models.Loans;
using Abp.BackgroundJobs;
using Hangfire;

namespace BookProject.Web.Controllers
{

    public class ManagerController : BookProjectControllerBase
    {

        private readonly IManageBookService _manageBookService;
        private readonly IManageCategoryService _manageCategoryService;
        private readonly IManageAuthorService _manageAuthorService;
        private readonly IMemberService _memberService;
        private readonly IBookService _bookService;
        private readonly IManageLoanService _manageLoanService;
        private readonly IManagePublisherService _managePublisherService;
        private readonly ILogActionService _logActionService;



        public ManagerController(IManageBookService manageBookService, IManageCategoryService manageCategoryService,
            IManageAuthorService manageAuthorService, IMemberService memberService, IManageLoanService manageLoanService
            , IManagePublisherService managePublisherService, ILogActionService logActionService, IBookService bookService)
        {
            _manageBookService = manageBookService;
            _manageCategoryService = manageCategoryService;
            _manageAuthorService = manageAuthorService;
            _memberService = memberService;
            _manageLoanService = manageLoanService;
            _managePublisherService = managePublisherService;
            _logActionService = logActionService;
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<ActionResult> index()
        {
            return View();
        }

        public string EncodeBase64(string password)
        {
            byte[] plainTextBytes = Encoding.UTF8.GetBytes(password);
            return Convert.ToBase64String(plainTextBytes);
        }

        public string DecodeBase64(string password)
        {
            byte[] base64EncodedBytes = Convert.FromBase64String(password);
            return Encoding.UTF8.GetString(base64EncodedBytes);
        }


        [Route("Manager/getAllBook")]
        [HttpGet]
        public async Task<IActionResult> GetAllBooks()
        {
            var books = await _manageBookService.GetAllBooks();
            List<BookDatatableModel> list = new List<BookDatatableModel>();

            foreach (var item in books)
            {
                var model = new BookDatatableModel();
                model.BookID = item.BookDTO.BookID;
                model.Title = item.BookDTO.Title;
                model.Description = item.BookDTO.description;
                model.CategoryID = item.BookDTO.CategoryID;
                model.CategoryName = item.BookDTO.Category.CategoryName;
                model.AuthorID = item.BookDTO.AuthorID;
                model.AuthorName = item.BookDTO.Author.AuthorName;
                model.PublisherID = item.BookDTO.PublisherID;
                model.PublisherName = item.BookDTO.Publisher.PublisherName;
                model.ISBN = item.BookDTO.ISBN;
                model.YearPublished = item.BookDTO.YearPublished;
                model.image = item.BookDTO.image;
                model.Quantity = item.BookDTO.quantity;
                list.Add(model);
            }
            return Ok(list);
        }


        [HttpGet]
        public async Task<IActionResult> manageBook()
        {
            var Role = HttpContext.Session.GetString("Role");
            var lisCate = await _manageCategoryService.listSelectCategory();
            var author = await _manageAuthorService.listSelectAuthor();
            var publisher = await _managePublisherService.listSelectPublisher();

            ViewBag.listCategory = lisCate;
            ViewBag.listAuthor = author;
            ViewBag.listPublisher = publisher;

            if (Role == "Admin" || Role == "Thủ thư")
            {
                return View();
            }

            return RedirectToAction("Index", "Home");
        }


        //xong
        [Route("Manager/createBook")]
        [HttpPost]
        public async Task<IActionResult> createBook(CreateBookInput book)
        {

            var newBook = await _manageBookService.createBook(book);
            if (newBook.bookDTO != null)
            {
                return Json(new { success = true, message = "Thêm thành công" });
            }

            return Json(new { success = false, message = "Thất bại" });
        }


        //xong
        [Route("Manager/editBook")]
        [HttpPost]
        public async Task<IActionResult> editBook(BookModel book)
        {

            var editBook = await _manageBookService.editBook(book);
            if (editBook.bookDTO != null)
            {
                return Json(new { success = true, message = "Sửa thành công" });

            }
            return Json(new { success = false, message = "Sửa thất bại" });

        }

        //xong
        [Route("Manager/deleteBook")]
        [HttpPost]
        public async Task<IActionResult> deleteBook(int id)
        {

            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Thủ thư")
            {

                var check = await _manageLoanService.FindLoanByBookID(id);
                if (check.loanDTO == null)
                {

                    var delete = await _manageBookService.deleBook(id);

                    if (delete == true)
                    {
                        return Json(new { success = true, message = "Xóa thành công" });
                    }

                }
                else
                {
                    return Json(new { success = false, message = "Không thể xóa sách này" });
                }
            }
            return RedirectToAction("Index", "Home");
        } 

        //////////////////////////category
        //

        [Route("Manager/GetAllCategories")]
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _manageCategoryService.GetAllCategoriesAsync();
            List<CategoryViewModel> list = new List<CategoryViewModel>();

            foreach (var item in categories)
            {
                var model = new CategoryViewModel();
                model.categoryID = item.categoryDTO.CategoryId;
                model.categoryName = item.categoryDTO.CategoryName;
                list.Add(model);
            }
            return Ok(list);
        }


        [HttpGet]
        public async Task<IActionResult> manageCategory()
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Thủ thư")
            {
                return View();
            }
            return RedirectToAction("Index", "Home");
        }
        
        //xong
        [Route("Manager/createCategory")]
        [HttpPost]
        public async Task<IActionResult> createCategory(CreateCategoryInput category)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Dữ liệu không hợp lệ" });
            }
            var cate = await _manageCategoryService.createCategory(category);
            if (cate.categoryDTO != null)
            {
                return Json(new { success = true, message = "Thành công" });
            }

            return Json(new { success = false, message = "Có lỗi xảy ra khi lưu danh mục." });
        }


        //xong
        [Route("Manager/editCategory")]
        [HttpPost]
        public async Task<IActionResult> EditCategory(EditCategoryInput category)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Dữ liệu không hợp lệ" });
            }

            var cate = await _manageCategoryService.editCategory(category);
            if (cate.categoryDTO != null)
            {
                return Json(new { success = true, message = "Thành công" });
            }
            return Json(new { success = false, message = "Có lỗi xảy ra khi lưu danh mục." });
        }


        //xong
        [Route("Manager/deleCategory")]
        [HttpPost]
        public async Task<IActionResult> deleteCategory(int id)
        {

            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Thủ thư")
            {
                var check = await _manageBookService.FindCategoryIdInBook(id);
                if (check.BookDTO == null)
                {

                    var dele = await _manageCategoryService.deleCategory(id);
                    if (dele == true)
                    {
                        return Json(new { success = true, message = "Thành công" });
                    }

                    return Json(new { success = false, message = "Có lỗi xảy ra khi lưu thể loại" });
                }
                TempData["Message"] = "Không thể xóa thể loại này";

                return RedirectToAction("manageCategory", "Manager");
            }
            return RedirectToAction("Index", "Home");
        }


        //////////////////////////Author
        //
        [Route("Manager/GetAllAuthors")]
        [HttpGet]
        public async Task<IActionResult> GetAllAuthors()
        {
            var authors = await _manageAuthorService.GetAllAuthor();
            List<AuthorViewModel> list = new List<AuthorViewModel>();

            foreach (var item in authors)
            {
                var model = new AuthorViewModel();
                model.AuthorId = item.authorDTO.AuthorId;
                model.AuthorName = item.authorDTO.AuthorName;
                list.Add(model);
            }
            return Ok(list);
        }


        [HttpGet]
        public async Task<IActionResult> manageAuthor()
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Thủ thư")
            {
                return View();
            }

            return RedirectToAction("Index", "Home");


        }

        //xong
        [Route("Manager/createAuthor")]
        [HttpPost]
        public async Task<IActionResult> createAuthor(CreateAuthorInput author)
        {

            var creauthor = await _manageAuthorService.createAuthor(author);
            if (creauthor != null)
            {
                return Json(new { success = true, message = "Thành công" });
            }

            return Json(new { success = false, message = "Lỗi" });
        }

        //xong
        [Route("Manager/editAuthor")]
        [HttpPost]
        public async Task<IActionResult> editAuthor(EditAuthorInput author)
        {


            var editauthor = await _manageAuthorService.editAuthor(author);
            if (editauthor.authorDTO != null)
            {
                return Json(new { success = true, message = "Thành công" });
            }

            return Json(new { success = false, message = "Lỗi" });
        }

        //xong

        [Route("Manager/deleAuthor")]
        [HttpPost]
        public async Task<IActionResult> deleteAuthor(int id)
        {
            var Role = HttpContext.Session.GetString("Role");

            if (Role == "Admin" || Role == "Thủ thư")
            {
                var check = await _manageBookService.FindAuthorIdInBook(id);
                if (check.BookDTO == null)
                {

                    var dele = await _manageAuthorService.deleAuthor(id);

                    if (dele == true)
                    {
                        return Json(new { success = true, message = "Thành công" });
                    }
                    return Json(new { success = false, message = "Thất bại" });
                }
                return Json(new { success = false, message = "Thất bại" });
            }
            return RedirectToAction("Index", "Home");
        }


        /////////////////////////Publisher
        //
        [Route("Manager/GetAllPublisher")]
        [HttpGet]
        public async Task<IActionResult> GetAllPublisher()
        {
            var publishers = await _managePublisherService.GetAllPublisher();
            List<PublisherViewModel> list = new List<PublisherViewModel>();
            
            foreach (var item in publishers)
            {
                
                var model = new PublisherViewModel();
                model.PublisherId = item.publisherDTO.PublisherId;
                model.PublisherName = item.publisherDTO.PublisherName;
                model.PublisherAddress = item.publisherDTO.PublisherAddress;
                model.PublisherPhone = item.publisherDTO.PublisherPhone;
                list.Add(model);
            }
            return Ok(list);
        }


        [HttpGet]
        public async Task<IActionResult> managePublisher()
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Thủ thư")
            {
                return View();
            }
            return RedirectToAction("Index", "Home");
        }

        //xong
        [Route("Manager/createPublisher")]
        [HttpPost]
        public async Task<IActionResult> createPublisher(CreatePublisherInput publisher)
        {

            var creapublisher = await _managePublisherService.createPublisher(publisher);
            if (creapublisher != null)
            {
                TempData["Message"] = "Thêm nhà xuất bản thành công";

                return Json(new { success = true, message = "Thành công" });
            }
            return Json(new { success = false, message = "Thất bại" });
        }


        //xong
        [Route("Manager/editPublisher")]
        [HttpPost]
        public async Task<IActionResult> editPublisher(EditPublisherInput publisher)
        {


            var editpublisher = await _managePublisherService.editPublisher(publisher);
            if (editpublisher != null)
            {
                TempData["Message"] = "Sửa nhà xuất bản thành công";

                return RedirectToAction("managePublisher", "Manager");
            }
            return RedirectToAction("managePublisher", "Manager");
        }


        //xong
        [Route("Manager/delePublisher")]
        [HttpPost]
        public async Task<IActionResult> deletePublisher(int id)
        {
            var userId = HttpContext.Session.GetString("userID");
            var userName = HttpContext.Session.GetString("Name");
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Thủ thư")
            {
                var check = await _manageBookService.FindPublisherIdInBook(id);
                if (check.BookDTO == null)
                {
                    var dele = await _managePublisherService.delePublisher(id);

                    if (dele == true)
                    {
                        //TempData["Message"] = "Xóa nhà xuất bản thành công";

                        return Json(new { success = true, message = "Thành công" });
                    }

                    return Json(new { success = false, message = "Có lỗi xảy ra khi lưu thể loại" });
                }
                TempData["Message"] = "Không thể xóa tác giả này này";

                return RedirectToAction("managePublisher", "Manager");
            }
            return RedirectToAction("Index", "Home");
        }


        ////////////////////////////////user
        ///
        //xong

        [Route("Manager/GetAllMember")]
        [HttpGet]
        public async Task<IActionResult> GetAllMember()
        {
            var members = await _memberService.GetAllMember();
            List<MemberViewModel> list = new List<MemberViewModel>();
            
            foreach (var item in members)
            {
                var model = new MemberViewModel();
                model.MemberID = item.memberDTO.MemberID;
                model.LastName = item.memberDTO.LastName;
                model.FirstName = item.memberDTO.FirstName;
                model.Address = item.memberDTO.Address;
                model.Email = item.memberDTO.Email;
                model.Phone = item.memberDTO.Phone;
                model.password = item.memberDTO.password;
                model.MemberRoleID = item.memberDTO.MemberRoleID;
                model.quantityLoan = item.memberDTO.quantityLoan;
                model.MemberRoleName = item.memberDTO.MemberRole.RoleName;
                list.Add(model);
            }
            return Ok(list);
        }


        [HttpGet]
        public async Task<IActionResult> manageMember()
        {
            var Role = HttpContext.Session.GetString("Role");

            if (Role == "Admin" || Role == "Manager")
            {
                var listRole = await _memberService.GetListRoleUserAndManager();
                var listRoleMU = await _memberService.GetListRoleUser();

                ViewBag.listRole = listRole;
                ViewBag.listRoleMU = listRoleMU;

                return View();

            }
            return RedirectToAction("Index", "Home");
        }

        //xong
        [Route("Manager/createMember")]
        [HttpPost]
        public async Task<IActionResult> createMember(CreateMemberInput members)
        {

            var check = await _memberService.FindMemberByEmail(members.Email);
            if (check.memberDTO != null)
            {
                TempData["Message"] = "Email đã tồn tại";
                var listRole = await _memberService.GetListRoleUserAndManager();
                var listRoleMU = await _memberService.GetListRoleUser();
                ViewBag.listRole = listRole;
                ViewBag.listRoleMU = listRoleMU;
                return Json(new { success = false, message = "Email đã tồn tại" });
            }

            var user = await _memberService.createMember(members);

            if (user != null)
            {
                return Json(new { success = true, message = "Thêm thành công" });
            }
            return Json(new { success = false, message = "Thêm thất bại" });
        }


        //xong
        [Route("Manager/editMember")]
        [HttpPost]
        public async Task<IActionResult> editMember(EditMemberInput users)
        {
            var Role = HttpContext.Session.GetString("Role");
            var find = await _memberService.getMemberById(users.MemberID);
            if (find.memberDTO == null)
            {
                return RedirectToAction("manageMember", "manager");
            }


            if (Role == "Admin" && find.memberDTO.MemberRoleID == 1)
            {
                return Json(new { success = false, message = "Không đủ quyền hạn để sửa" });
            }

            if (Role == "Thủ thư" && find.memberDTO.MemberRoleID == 1)
            {
                return Json(new { success = false, message = "Không đủ quyền hạn để sửa" });
            }
            
            if (Role == "Thủ thư" && find.memberDTO.MemberRoleID == 3)
            {
                return Json(new { success = false, message = "Không đủ quyền hạn để sửa" });
            }

            
            var edituser = await _memberService.editMember(users);

            if (edituser != null)
            {
                return Json(new { success = true, message = "Sửa thành công" });
            }
            return Json(new { success = false, message = "Không thể sửa" });
        }

        //xong
        [Route("Manager/deleteMember")]
        [HttpPost]
        public async Task<IActionResult> deleteMember(int id)
        {
            var userId = HttpContext.Session.GetString("userID");
            var userName = HttpContext.Session.GetString("Name");
            var Role = HttpContext.Session.GetString("Role");

            if (Role == "Admin" || Role == "Thủ thư")
            {
                var find = await _memberService.getMemberById(id);

                if (find.memberDTO == null)
                {
                    return RedirectToAction("manageMember", "manager");
                }
                var check = await _manageLoanService.FindLoanByMemberID(id);


                if (check.loanDTO == null)
                {

                    if (Role == "Admin" && find.memberDTO.MemberRoleID != 1)
                    {
                        var deleuser = await _memberService.deleMember(id);

                        if (deleuser == true)
                        {
                            return Json(new { success = true, message = "Xóa thành công" });
                        }
                        return Json(new { success = false, message = "Xóa thất bại" });
                    }

                    if (Role == "Admin" && find.memberDTO.MemberRoleID == 1)
                    {
                        return Json(new { success = false, message = "Bạn không đủ quyền hạn để xóa" });
                    }

                    if (Role == "Thủ thư" && find.memberDTO.MemberRoleID == 1 || find.memberDTO.MemberRoleID == 3)
                    {
                        return Json(new { success = false, message = "Bạn không đủ quyền hạn để xóa" });
                    }

                    if (Role == "Thủ thư" && find.memberDTO.MemberRoleID == 2)
                    {
                        var deleuser = await _memberService.deleMember(id);
                        if (deleuser == true)
                        {
                            return Json(new { success = true, message = "Xóa thành công" });
                        }
                        return Json(new { success = false, message = "Xóa thất bại" });
                    }

                }
                else
                {
                    return Json(new { success = false, message = "Bạn không thể xóa người dùng này" });
                }

            }
            return RedirectToAction("Index", "Home");
        }



        //////////////////////LOAN
        //
        [Route("Manager/GetAllLoan")]
        [HttpGet]
        public async Task<IActionResult> GetAllLoan()
        {
            var loans = await _manageLoanService.GetAllLoan();
            List<LoanViewModel> list = new List<LoanViewModel>();

            foreach (var item in loans)
            {
                var model = new LoanViewModel();
                model.LoanID = item.loanDTO.LoanID;
                model.ReturnDate = item.loanDTO.ReturnDate;
                model.LoanDate = item.loanDTO.LoanDate;
                model.status = item.loanDTO.status;
                model.MemberName = item.loanDTO.Member.LastName;
                model.MemberID = item.loanDTO.MemberID;
                model.BookID = item.loanDTO.BookID;
                model.Tittle = item.loanDTO.Book.Title;
                model.image = item.loanDTO.Book.image;
                list.Add(model);
            }
            return Ok(list);
        }

        [HttpGet]
        public async Task<IActionResult> manageLoan()
        {
            

            var Role = HttpContext.Session.GetString("Role");
            ViewBag.listBook = await _bookService.listSelectBook();

            if (Role == "Admin" || Role == "Manager")
            {
                return View();
            }
            return RedirectToAction("Index", "Home");
        }
        

        //xong
        [Route("Manager/createLoan")]
        [HttpPost]
        public async Task<IActionResult> createLoan(CreateLoanInput loan)
        {
            //sloan.LoanDate = DateTime.Now;
            var checkbook = await _bookService.getBookById(loan.BookID);
            var checkuser = await _memberService.getMemberById(loan.MemberID);

            if (checkuser.memberDTO == null)
            {
                TempData["Message"] = "Người dùng không tồn tại";
                var listbook = await _bookService.listSelectBook();
                ViewBag.listBook = listbook;
                return RedirectToAction("manageLoan", "Manager");
            }

            if (loan.LoanDate > loan.ReturnDate)
            {
                TempData["Message"] = "Ngày trả Không thể nhỏ hơn ngày mượn";
                var listbook = await _bookService.listSelectBook();
                ViewBag.listBook = listbook;
                return RedirectToAction("manageLoan", "Manager");
            }

            if (checkuser.memberDTO.quantityLoan == 5)
            {
                var listbook = await _bookService.listSelectBook();

                ViewBag.listBook = listbook;
                TempData["Message"] = "Người dùng đã mượn tối đa 5 quyến sách";
                return RedirectToAction("manageLoan", "Manager");
            }

            if (checkbook.BookDTO.quantity == 0)
            {
                var listbook = await _bookService.listSelectBook();
                ViewBag.listBook = listbook;
                TempData["Message"] = "Sách này đã hết";
                return RedirectToAction("manageLoan", "Manager");
            }


            var newLoan = await _manageLoanService.createLoan(loan);
            if (newLoan.loanDTO != null)
            {
                return Json(new { success = true, message = "Thêm phiếu thành công" });
            }
            return RedirectToAction("manageLoan", "Manager");
        }



        //xong
        [Route("Manager/editLoan")]
        [HttpPost]
        public async Task<IActionResult> editLoan(EditLoanInput loans)
        {
            var edtiloan = await _manageLoanService.editloan(loans);
            if (edtiloan.loanDTO != null)
            {
                TempData["Message"] = "Sửa thành công";
                return RedirectToAction("manageLoan", "Manager");
            }
            return RedirectToAction("manageLoan", "Manager");
        }


        ////xong
        //public async Task<IActionResult> memberloanBook(int id)
        //{
        //    var find = _loanRepository.GetMemberLoanBook(id).ToList();
        //    List<Model.Book> listBook = new List<Model.Book>();
        //    Member findUser = new Member();
        //    var resuilt = new MemberLoanBookModel();

        //    foreach (var item in find)
        //    {
        //        var temp = await _bookRepository.FindBookID(item.BookID);
        //        findUser = await _memberRepository.FindUserID(item.MemberID);
        //        listBook.Add(temp);
        //    }
        //    resuilt.listBook = listBook.ToList();
        //    resuilt.Member = findUser;
        //    return View(resuilt);
        //}

        //[HttpGet]
        //public async Task<IActionResult> logHistory()
        //{
        //    var Role = HttpContext.Session.GetString("Role");
        //    if (Role == "Admin" || Role == "Thủ thư")
        //    {
        //        var listLog = _log.GetAll().OrderByDescending(p => p.createLog).ToList();

        //        return View(listLog);
        //    }

        //    return RedirectToAction("index", "home");
        //}

        [Route("Manager/GetAllAcceptLoan")]
        [HttpGet]
        public async Task<IActionResult> GetAllAcceptLoan()
        {
            var loans = await _manageLoanService.GetAllAcceptLoan();
            List<AcceptLoanViewModel> list = new List<AcceptLoanViewModel>();

            foreach (var item in loans)
            {
                var model = new AcceptLoanViewModel();
                model.LoanID = item.loanDTO.LoanID;
                model.ReturnDate = item.loanDTO.ReturnDate;
                model.LoanDate = item.loanDTO.LoanDate;
                model.accept = item.loanDTO.acceptLoan;
                model.MemberName = item.loanDTO.Member.LastName;
                model.MemberID = item.loanDTO.MemberID;
                model.BookID = item.loanDTO.BookID;
                model.Tittle = item.loanDTO.Book.Title;
                model.image = item.loanDTO.Book.image;
                list.Add(model);
            }

            return Ok(list);
        }
        
        [HttpGet]
        public async Task<IActionResult> manageAcceptLoan()
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Thủ thư")
            {
              return View();

            }
            return RedirectToAction("Index", "Home");
        }
           
        [Route("Manager/acceptLoan")]
        [HttpPost]
        public async Task<IActionResult> acceptLoan(int id)
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Thủ thư")
            {
                var findLoan = await _manageLoanService.getLoanById(id);
                var checkbook = await _bookService.getBookById(findLoan.loanDTO.BookID);
                var checkuser = await _memberService.getMemberById(findLoan.loanDTO.MemberID);
                
                if (checkuser.memberDTO.quantityLoan == 5)
                {

                    TempData["Message"] = "Người dùng đã mượn tối đa 5 quyến sảch";
                    return RedirectToAction("manageAcceptLoan", "manager");
                }

                if (checkbook.BookDTO.quantity == 0)
                {
                    
                    TempData["Message"] = "Sách này đã hết";
                    return RedirectToAction("manageAcceptLoan", "manager"); 
                }


                var acceptloan = new AcceptLoanInput    
                {
                    LoanID=findLoan.loanDTO.LoanID,
                    BookID = findLoan.loanDTO.BookID,
                    MemberID = findLoan.loanDTO.MemberID,
                    LoanDate = findLoan.loanDTO.LoanDate,
                    ReturnDate = findLoan.loanDTO.ReturnDate,
                    acceptLoan = findLoan.loanDTO.acceptLoan,
                    status = findLoan.loanDTO.status,                    
                };
                
                var check = await _manageLoanService.acceptLoan(acceptloan);
                                
                if (check.loanDTO != null)
                {
                    TempData["Message"] = "Duyệt thành công";
                }

                return RedirectToAction("manageAcceptLoan", "manager");
            }
            return RedirectToAction("index", "home");
        }

    }
}
