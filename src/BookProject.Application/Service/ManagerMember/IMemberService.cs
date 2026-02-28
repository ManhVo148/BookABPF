using Abp.Application.Services;
using BookProject.Application.Shared.Books.DTO.MemberDTO;
using BookProject.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Service.ManagerMember
{
    public interface IMemberService:IApplicationService
    {
        string EncodeBase64(string password);
        string DecodeBase64(string password);

        Task<CreateMemberViewDto> createMember(CreateMemberInput input);
        Task<EditMemberViewDto> editMember(EditMemberInput input);
        Task<bool> deleMember(int id);
        Task<GetMemberViewDto> getMemberById(int id);
        Task<GetMemberViewDto> FindMemberByEmail(string email);
        Task<IEnumerable<MemberRole>> GetListRoleUserAndManager();
        Task<IEnumerable<MemberRole>> GetListRoleUser();
        Task<List<GetMemberViewDto>> GetAllMember();

    }
}
