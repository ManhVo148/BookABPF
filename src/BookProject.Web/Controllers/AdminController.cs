using Abp.Domain.Repositories;
using BookProject.Model;
using BookProject.Service.Book;
using BookProject.Service.ManagePublisher;
using BookProject.Service.ManagerAuthor;
using BookProject.Service.ManagerBook;
using BookProject.Service.ManagerCategory;
using BookProject.Service.ManagerLoan;
using BookProject.Service.ManagerMember;
using Hangfire;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace BookProject.Web.Controllers
{
    public class AdminController : BookProjectControllerBase
    {
        private readonly IBookService _bookService;
        private readonly IManageBookService _manageBookService;
        private readonly IManageCategoryService _manageCategoryService;
        private readonly IManageAuthorService _manageAuthorService;
        private readonly IMemberService _memberService;
        private readonly IManageLoanService _manageLoanService;
        private readonly IManagePublisherService _managePublisherService;

        public AdminController(IManageBookService manageBookService, IManageCategoryService manageCategoryService
            , IManageAuthorService manageAuthorService,  IMemberService memberService, IManageLoanService manageLoanService,
            IBookService bookService, IManagePublisherService managePublisherService
            )
        {
           
            _manageBookService = manageBookService;
            _manageCategoryService = manageCategoryService;
            _manageAuthorService = manageAuthorService;
            _memberService = memberService;
            _manageLoanService = manageLoanService;
            _managePublisherService = managePublisherService;        
            _bookService = bookService;

        }

        
        public async Task<IActionResult> Index()
        {
            var Role = HttpContext.Session.GetString("Role");
            if (Role == "Admin" || Role == "Thủ thư")
            {
                var sumBook = await _bookService.sumBook();
                var listLoan = await _manageLoanService.getListLoan();
                var listCate = await _manageCategoryService.getCategoryCount();
                var listAuthor = await _manageAuthorService.getAuthorCount();
                var listPublisher = await _managePublisherService.getPublisherCount();
                int chuatra = 0;
                foreach(var item in listLoan)
                {
                    if(item.status== false && item.acceptLoan == true)
                    {
                        chuatra++;
                    }
                }
                    
                int totalBook = sumBook + chuatra;
                ViewBag.quantityBook = totalBook;
                ViewBag.chuatra = chuatra;
                ViewBag.availableBook = totalBook - chuatra;
                ViewBag.listCate=listCate;
                ViewBag.listAuthor = listAuthor;
                ViewBag.listPublisher = listPublisher;
                return View();
            }
            
            return RedirectToAction("Index","Home");
        }
    }
}
