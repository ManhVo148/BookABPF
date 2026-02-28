using Abp.Application.Services;
using Abp.Domain.Repositories;
using AutoMapper;
using AutoMapper.Execution;
using BookProject.Application.Shared.Books.DTO.AuthorDTO;
using BookProject.Application.Shared.Books.DTO.BookDTO;
using BookProject.Application.Shared.Books.DTO.CategoryDTO;
using BookProject.Application.Shared.Books.DTO.LoanDTO;
using BookProject.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Service.ManagerLoan
{
    public class ManageLoanService : IApplicationService, IManageLoanService
    {

        private readonly IRepository<Loan> _loan;
        private readonly IRepository<Model.Member> _member;
        private readonly IRepository<Model.Book> _book;
        private readonly IMapper _mapper;
        public ManageLoanService(IRepository<Loan> loan, 
            IRepository<Model.Book> book, IRepository<Model.Member> member,  
            IMapper mapper)
        {
            _loan = loan;     
            _book = book;
            _member = member;
            _mapper = mapper;
        }
                 
        public async Task<List<GetLoanViewDto>> GetAllLoan()
        {
            var loans = await _loan.GetAllIncluding(b => b.Book, b => b.Member).Where(p => p.acceptLoan==true).ToListAsync();

            return loans.Select(c => new GetLoanViewDto
            {
                loanDTO = new LoanDTO
                {
                    LoanID= c.LoanID,
                    BookID= c.BookID,
                    LoanDate=c.LoanDate,
                    ReturnDate=c.ReturnDate,
                    MemberID= c.MemberID,
                    status=c.status,
                    Member=c.Member,
                    Book=c.Book,
                    acceptLoan=c.acceptLoan,

                }
            }).ToList();
        }

        public async Task<List<GetLoanViewDto>> GetAllAcceptLoan()
        {
            var loans = await _loan.GetAllIncluding(b => b.Book, b => b.Member).Where(p => p.acceptLoan==false).ToListAsync();

            return loans.Select(c => new GetLoanViewDto
            {
                loanDTO = new LoanDTO
                {
                    LoanID = c.LoanID,
                    BookID = c.BookID,
                    LoanDate = c.LoanDate,
                    ReturnDate = c.ReturnDate,
                    MemberID = c.MemberID,
                    status = c.status,
                    Member = c.Member,
                    Book = c.Book,
                    acceptLoan = c.acceptLoan,

                }
            }).ToList();
        }

        public async Task<CreateLoanViewDto> createLoan(CreateLoanInput input)
        {
            var check = await _book.GetAllIncluding(p => p.Category).Include(p => p.Author).Include(p => p.Publisher).FirstOrDefaultAsync(p => p.BookID == input.BookID);
            var checkuser = await _member.FirstOrDefaultAsync(p => p.MemberID == input.MemberID);



            if (check == null)
            {
                return null;
            }

            if (check.quantity <= 0)
            {
                return null;
            }

            check.quantity -= 1;
            checkuser.quantityLoan += 1;

            var loan = _mapper.Map<Loan>(input);
            loan.acceptLoan = true;
            await _member.UpdateAsync(checkuser);
            await _book.UpdateAsync(check);
            await _loan.InsertAsync(loan);

            var loanDTO = _mapper.Map<LoanDTO>(loan);
            return new CreateLoanViewDto { loanDTO = loanDTO };

        }

        //public async Task<bool> deleLoan(Loan loans)
        //{
        //    var find = await _loan.GetAllIncluding(p => p.Book).Include(p => p.Member).FirstOrDefaultAsync(p => p.LoanID == (int)loans.BookID);
        //    await _loan.DeleteAsync(find);
        //    return true;
        //}

        public async Task<EditLoanViewDto> editloan(EditLoanInput input)
        {
            var editLoan = await _loan.GetAllIncluding(p=>p.Book).FirstOrDefaultAsync(p=>p.LoanID== input.LoanID);
            var find = await _book.GetAllIncluding(p => p.Category).Include(p => p.Author).Include(p => p.Publisher).FirstOrDefaultAsync(p => p.BookID == input.BookID);
            var finduser = await _member.FirstOrDefaultAsync(p=>p.MemberID==input.MemberID);
            if(editLoan.status== true && input.status== false)
            {
                find.quantity -= 1;
                finduser.quantityLoan += 1;
            }

            if(editLoan.status == false && input.status == true) {
                find.quantity += 1;
                finduser.quantityLoan -= 1;
            }
            editLoan.BookID = input.BookID;
            editLoan.status = input.status;
            editLoan.LoanDate = input.LoanDate;
            editLoan.ReturnDate = input.ReturnDate;
            await _member.UpdateAsync(finduser);
            await _book.UpdateAsync(find);
            await _loan.UpdateAsync(editLoan);
            var loanDto = _mapper.Map<LoanDTO>(editLoan);
            return new EditLoanViewDto { loanDTO = loanDto };
        }


        public async Task<AcceptLoanViewDto> acceptLoan(AcceptLoanInput input)
        {
            var check = await _book.GetAllIncluding(p => p.Category).Include(p => p.Author).Include(p => p.Publisher).FirstOrDefaultAsync(p => p.BookID == input.BookID);
            var checkuser = await _member.FirstOrDefaultAsync(p=>p.MemberID == input.MemberID);


            if (check == null)
            {
                return null;
            }

            if (check.quantity <= 0)
            {
                return null;
            }
            if (input.status == false)
            {
                check.quantity -= 1;
                checkuser.quantityLoan += 1;
            }

            var find = await _loan.GetAllIncluding(p => p.Book).FirstOrDefaultAsync(p => p.LoanID == input.LoanID);
            find.acceptLoan = true;

            await _member.UpdateAsync(checkuser);
            await _book.UpdateAsync(check);
            await _loan.UpdateAsync(find);

            var loanDto = _mapper.Map<LoanDTO>(find);
            return new AcceptLoanViewDto { loanDTO=loanDto};
        }

        public async Task<GetLoanViewDto> getLoanById(int id)
        {
            var loan = await _loan.GetAllIncluding(p => p.Member, p => p.Book)
                    .FirstOrDefaultAsync(p => p.LoanID == id);
            var loanDTO = _mapper.Map<LoanDTO>(loan);           
            return new GetLoanViewDto { loanDTO = loanDTO };
        }

        public async Task<GetLoanViewDto> FindLoanByMemberID(int id)
        {
            var find = await _loan.GetAllIncluding(p => p.Book).Include(p => p.Member).FirstOrDefaultAsync(p => p.MemberID == id);
            var loanDto = _mapper.Map<LoanDTO>(find);
            return new GetLoanViewDto { loanDTO = loanDto };
        }

        public async Task<GetLoanViewDto> FindLoanByBookID(int id)
        {
            var find = await _loan.GetAllIncluding(p => p.Book).Include(p => p.Member).FirstOrDefaultAsync(p => p.BookID == id);
            var loanDto = _mapper.Map<LoanDTO>(find);
            return new GetLoanViewDto { loanDTO = loanDto };
        }

        public async Task<IEnumerable<Loan>> getListLoan()
        {
            return  _loan.GetAllIncluding(p=>p.Book, p =>p.Member);
        }

    }
}
