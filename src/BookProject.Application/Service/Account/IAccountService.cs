
using Abp.Application.Services;
using BookProject.Application.Shared.Books.DTO.MemberDTO;
using BookProject.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Service.Account
{
    public interface IAccountService : IApplicationService
    {
        Task<LoginViewDto> Login(LoginModel input);
        string EncodeBase64(string password);
        string DecodeBase64(string password);

        Task<(bool isSuccess, string message)> Register(RegisterModel model);

        Task<(bool isSuccess, string message)> ChangePassword(int userId, string oldPassword, string newPassword);



        //Task<IEnumerable<MemberRole>> GetListRoleUserAndManager();
        //Task<IEnumerable<MemberRole>> GetListRoleUser();
    }
}
