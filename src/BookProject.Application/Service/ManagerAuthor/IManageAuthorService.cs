using Abp.Application.Services;
using BookProject.Application.Shared.Books.DTO.AuthorDTO;
using BookProject.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Service.ManagerAuthor
{
    public interface IManageAuthorService:IApplicationService
    {
        Task<IEnumerable<GetAuthorViewDto>> listSelectAuthor();
        Task<CreateAuthorViewDto> createAuthor(CreateAuthorInput author);
        Task<EditAuthorViewDto> editAuthor(EditAuthorInput author);
        Task<bool> deleAuthor(int id);
        Task<GetAuthorViewDto> GetAuthorById(int id);

        Task<int> getAuthorCount();

        Task<List<GetAuthorViewDto>> GetAllAuthor();
    }
}
