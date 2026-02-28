using Abp.Application.Services;
using BookProject.Application.Shared.Books.DTO.BookDTO;
using BookProject.Application.Shared.Books.DTO.LoanDTO;
using BookProject.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Service.Book
{
    public interface IBookService: IApplicationService
    {
        Task<PaginatedList<listbookPaginatedViewDto>> listBookPaginated(string sortOrder, string currentFilter, string searchString, int? pageNumber, int? id);
        Task<PaginatedList<ListLoanPaginatedViewDto>> listSVLoanBookPaginated(string sortOrder, string currentFilter, string searchString, int? pageNumber, int? userid);
        Task<GetBookViewDto> getBookById(int id);
        Task<CreateSVLoanViewDto> createSVLoan(CreateSVLoanInput input, int bookId, int userId);

        Task<int> sumBook();
     
        Task<IEnumerable<GetBookViewDto>> listSelectBook();
 
    }
}
