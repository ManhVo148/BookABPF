using Abp.Application.Services;
using BookProject.Application.Shared.Books.DTO.BookDTO;
using BookProject.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Service.ManagerBook
{
    public interface IManageBookService: IApplicationService
    {

        Task<CreateBookViewDto> createBook(CreateBookInput book);
        Task<EditBookViewDto> editBook(BookModel book);
        Task<bool> deleBook(int id);
        Task<List<GetBookViewDto>> GetAllBooks();
        Task<GetBookViewDto> FindCategoryIdInBook(int id);
        Task<GetBookViewDto> FindAuthorIdInBook(int id);
        Task<GetBookViewDto> FindPublisherIdInBook(int id);
    }
}
