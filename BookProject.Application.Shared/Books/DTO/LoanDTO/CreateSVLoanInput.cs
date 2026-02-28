using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Application.Shared.Books.DTO.LoanDTO
{
    public class CreateSVLoanInput
    {
        public int BookID { get; set; }
        public int MemberID { get;set; }
        public bool acceptLoan { get; set; }

        public bool status { get; set; }
    
        public DateTime ReturnDate { get; set; }
        public DateTime LoanDate { get; set; }
    }
}
