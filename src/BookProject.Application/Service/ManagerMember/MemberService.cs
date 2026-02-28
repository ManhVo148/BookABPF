
using Abp.Application.Services;
using Abp.Domain.Repositories;
using AutoMapper;
using AutoMapper.Execution;
using BookProject.Application.Shared.Books.DTO.BookDTO;
using BookProject.Application.Shared.Books.DTO.CategoryDTO;
using BookProject.Application.Shared.Books.DTO.MemberDTO;
using BookProject.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Service.ManagerMember
{
    public class MemberService : IApplicationService, IMemberService
    {
        private readonly IRepository<Model.Member> _member;
        private readonly IRepository<MemberRole> _memberRole;
        private readonly IMapper _mapper;

        public MemberService(IRepository<Model.Member> member, IMapper mapper, IRepository<MemberRole> memberRole)
        {
            _member = member;
            _memberRole = memberRole;
            _mapper = mapper;
        }

        public async Task<List<GetMemberViewDto>> GetAllMember()
        {
            var categories = await _member.GetAllIncluding(p=>p.MemberRole)
                .Where(c => !c.isDeleted)
                .ToListAsync();

            return categories.Select(c => new GetMemberViewDto
            {
                memberDTO = new MemberDTO
                {
                    MemberID = c.MemberID,
                    MemberRoleID = c.MemberRoleID,
                    LastName = c.LastName,
                    FirstName = c.FirstName,
                    Phone=c.Phone,
                    Email=c.Email,
                    Address=c.Address,
                    password=c.password,
                    quantityLoan=c.quantityLoan,    
                    MemberRole=c.MemberRole,
                    
                }
            }).ToList();
        }
        public async Task<GetMemberViewDto> getMemberById(int id)
        {
            var find = await _member.GetAllIncluding(p=>p.MemberRole).FirstOrDefaultAsync(p => p.MemberID == id);
           
            var memberDto= _mapper.Map<MemberDTO>(find);

            return new GetMemberViewDto { memberDTO = memberDto };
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

        public async Task<CreateMemberViewDto> createMember(CreateMemberInput input)
        {
            input.password = EncodeBase64(input.password);
            var member = _mapper.Map<Model.Member>(input);

            await _member.InsertAsync(member);

            var memberDto= _mapper.Map<MemberDTO>(member);
            return new CreateMemberViewDto { memberDTO= memberDto };
        }

        public async Task<bool> deleMember(int id)
        {
            var find = await _member.FirstOrDefaultAsync(p => p.MemberID == id);
            if (find == null)
            {
                return false;
            }
            find.isDeleted = true;
            await _member.UpdateAsync(find);

            return true;
        }

        public async Task<EditMemberViewDto> editMember(EditMemberInput input)
        {
            var find = await _member.GetAllIncluding(p => p.MemberRole).FirstOrDefaultAsync(p => p.MemberID == input.MemberID);
            find.LastName = input.LastName;
            find.FirstName = input.FirstName;
            find.Email = input.Email;
            find.Phone = input.Phone;
            find.password = EncodeBase64(input.password);
            find.MemberRoleID = input.MemberRoleID;

            await _member.UpdateAsync(find);

            var memberDto = _mapper.Map<MemberDTO>(find);
            return new EditMemberViewDto { memberDTO=memberDto};
        }

       

        public async Task<IEnumerable<MemberRole>> GetListRoleUserAndManager()
        {
          //  var listRole = _memberRepository.GetListRoleUserAndManager();
            var listrole =  _memberRole.GetAll().Where(p => p.RoleName == "Sinh Viên" || p.RoleName == "Thủ thư").ToListAsync();
            return await listrole;
        }

        public async Task<IEnumerable<MemberRole>> GetListRoleUser()
        {
            //var listRole = _memberRepository.GetListRoleUser();
            var listrole= _memberRole.GetAll().Where(p => p.RoleName == "Sinh Viên").ToListAsync();
            return await listrole;
        }

        public async Task<GetMemberViewDto> FindMemberByEmail(string email)
        {
            var find = await _member.FirstOrDefaultAsync(p => p.Email == email);

            var memberDto = _mapper.Map<MemberDTO>(find);
            return new GetMemberViewDto { memberDTO=memberDto };
        }
    }
}
