using Abp.Application.Services;
using BookProject.Application.Shared.Books.DTO.BookDTO;
using BookProject.Application.Shared.Books.DTO.LoanDTO;
using BookProject.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Service.ManagerLoan
{
    public interface IManageLoanService : IApplicationService
    {

        Task<GetLoanViewDto> getLoanById(int id);
        Task<CreateLoanViewDto> createLoan(CreateLoanInput input);
        Task<EditLoanViewDto> editloan(EditLoanInput input);

        Task<AcceptLoanViewDto> acceptLoan(AcceptLoanInput input);
        Task<GetLoanViewDto> FindLoanByMemberID(int id);
        Task<GetLoanViewDto> FindLoanByBookID(int id);

        Task<IEnumerable<Loan>> getListLoan();
        Task<List<GetLoanViewDto>> GetAllLoan();
        Task<List<GetLoanViewDto>> GetAllAcceptLoan();
    }
}
