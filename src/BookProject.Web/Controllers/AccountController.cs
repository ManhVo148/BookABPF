using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Threading.Tasks;
using System;
using BookProject.Model;

using Abp.Domain.Repositories;

using AutoMapper.Execution;
using BookProject.Service.Account;
using BookProject.Application.Shared.Books.DTO.MemberDTO;
using BookProject.Web.Models.Books;

namespace BookProject.Web.Controllers
{
    public class AccountController : BookProjectControllerBase
    {
        private readonly IAccountService _accountService;
        public AccountController(IAccountService accountService)
        {
          
            _accountService = accountService;
        }

        public static string EncodeBase64(string plainText)
        {
            byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);
            return Convert.ToBase64String(plainTextBytes);
        }

        public static string DecodeBase64(string base64EncodedData)
        {
            byte[] base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
            return Encoding.UTF8.GetString(base64EncodedBytes);
        }
        [Route("Account/Login")]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [Route("Account/Login")]
        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _accountService.Login(model);

            if (user.memberDTO == null)
            {
                ModelState.AddModelError(string.Empty, "Sai email hoặc mật khẩu");
                return View(model);
            }

            HttpContext.Session.SetString("LoginSuccess", "true");
            HttpContext.Session.SetString("Name", user.memberDTO.FirstName+" "+user.memberDTO.LastName);
            HttpContext.Session.SetString("userID", user.memberDTO.MemberID.ToString());
            HttpContext.Session.SetString("Role", user.memberDTO.MemberRole.RoleName);
            if(user.memberDTO.MemberRoleID == 2) {
                TempData["Message"] = "Đăng nhập thành công";
                return RedirectToAction("Index", "Home");
            }

            TempData["Message"] = "Đăng nhập thành công";
            return RedirectToAction("Index", "Admin");
        }

        [Route("Account/Logout")]
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [Route("Account/Register")]
        [HttpGet]
        public IActionResult Register()
        {
            var checkLogin = HttpContext.Session.GetString("LoginSuccess");
            if (checkLogin == "true")
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [Route("Account/Register")]
        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (isSuccess, message) = await _accountService.Register(model);

            if (!isSuccess)
            {
                ModelState.AddModelError("Email", message);
                return View(model);
            }

            TempData["Message"] = message;
            return RedirectToAction("Index", "Home");
        }

        [Route("Account/ChangePass")]
        [HttpGet]
        public IActionResult ChangePass()
        {
            var check = HttpContext.Session.GetString("LoginSuccess");
            if (check == "true")
            {
                return View();
            }
            return RedirectToAction("Index", "Home");
        }

        [Route("Account/ChangePass")]
        [HttpPost]
        public async Task<IActionResult> ChangePass(ChangePassModel model)
        {
            var userID = HttpContext.Session.GetString("userID");
            var (isSuccess, message) = await _accountService.ChangePassword(Int32.Parse(userID), model.oldPassword, model.newPassword);
            if (!isSuccess)
            {
                TempData["Message"] = message;
                return RedirectToAction("ChangePass", "Account");
            }

            TempData["Message"] = message;
            return View();
        }

        //[HttpGet]
        //public async Task<IActionResult> ForgotPass()
        //{
        //    return View();
        //}

        //[HttpPost]
        //public async Task<IActionResult> ForgotPass(string email)
        //{
        //    var findEmail = await _userRepository.FindUserByEmail(email);

        //    if (findEmail != null)
        //    {
        //        TempData["send"] = "Mật khẩu đã gửi về mail, vui lòng kiểm tra email";

        //        MailModel content = new MailModel
        //        {
        //            To = email,
        //            Subject = "Quên mật khẩu BookCore",
        //            Body = "<p><strong> Đừng quên mật khẩu nữa nhé: " + DecodeBase64(findEmail.password) + "</strong></p>"
        //        };

        //        _sendMailService.SendMail(content);

        //        return RedirectToAction("ForgotPass", "Account");
        //    }
        //    else
        //    {
        //        TempData["send"] = "Email không tồn tại hoặc sai email";
        //        return RedirectToAction("ForgotPass", "Account");
        //    }

        //}
    }
}
