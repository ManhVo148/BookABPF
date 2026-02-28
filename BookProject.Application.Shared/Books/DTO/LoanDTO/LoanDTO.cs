using Abp.Application.Services.Dto;
using BookProject.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Application.Shared.Books.DTO.LoanDTO
{
    public class LoanDTO:EntityDto
    {
        public int LoanID { get; set; }

        public int BookID { get; set; }

        public Book Book { get; set; }

        public int MemberID { get; set; }
        public Member Member { get; set; }

        public DateTime LoanDate { get; set; }

        public DateTime? ReturnDate { get; set; }
        public bool status { get; set; }
        public bool acceptLoan { get; set; }

    }
}
