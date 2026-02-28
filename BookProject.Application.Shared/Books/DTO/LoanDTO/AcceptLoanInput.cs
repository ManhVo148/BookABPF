using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Application.Shared.Books.DTO.LoanDTO
{
    public class AcceptLoanInput
    {
        public int LoanID { get; set; }
        public int BookID { get; set; }


        public int MemberID { get; set; }

        public DateTime LoanDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public bool status { get; set; }
        public bool acceptLoan { get; set; }
    }
}
