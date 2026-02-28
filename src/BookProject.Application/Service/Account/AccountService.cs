

using Abp.Application.Services;
using Abp.Domain.Repositories;
using AutoMapper;
using BookProject.Application.Shared.Books.DTO.MemberDTO;
using BookProject.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Service.Account
{
    public class AccountService : IApplicationService, IAccountService
    {
        private readonly IRepository<Member> _member;
        private readonly IMapper _mapper;
        public AccountService(IRepository<Member> member, IMapper mapper)
        {
            _member = member;
            _mapper = mapper;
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
        public async Task<LoginViewDto> Login(LoginModel input)
        {
            var md5 = EncodeBase64(input.Password);
            var login= await _member.GetAllIncluding(p=>p.MemberRole).FirstOrDefaultAsync(p=>p.Email==input.Email && p.password==md5);

            var loginDto= _mapper.Map<MemberDTO>(login);

            return new LoginViewDto { memberDTO=loginDto };

        }

        public async Task<(bool isSuccess, string message)> Register(RegisterModel model)
        {
            var checkMail=await  _member.GetAll().FirstOrDefaultAsync(_member=>_member.Email==model.Email);
            if (checkMail!=null)
            {
                return (false, "Email đã tồn tại");
            }

            var user = new Member
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                password = EncodeBase64(model.Password),
                Phone = model.phone,
                quantityLoan = 0,
                MemberRoleID = 2
            };
            
            _member.Insert(user);


            return (true, "Đăng ký thành công");
        }

        public async Task<(bool isSuccess, string message)> ChangePassword(int userId, string oldPassword, string newPassword)
        {
            var md5OldPass = EncodeBase64(oldPassword);
            var md5NewPass = EncodeBase64(newPassword);

            // var user = await _bookContext.Users.FirstOrDefaultAsync(u => u.password == md5OldPass && u.userID == userId);
            var user = await _member.FirstOrDefaultAsync(p=>p.password==md5OldPass && p.MemberID==userId);
            if (user == null)
            {
                return (false, "Mật khẩu cũ không giống");
            }

            user.password = md5NewPass;
            await _member.UpdateAsync(user);
            return (true, "Đổi mật khẩu thành công");
        }


        //public Task<IEnumerable<MemberRole>> GetListRoleUserAndManager()
        //{
        //    throw new NotImplementedException();
        //}

        //public Task<IEnumerable<MemberRole>> GetListRoleUser()
        //{
        //    throw new NotImplementedException();
        //}
    }
}
