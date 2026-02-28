using BookProject.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;

namespace BookProject.Application.Shared.Books.DTO.MemberDTO
{
    public class MemberDTO: EntityDto
    {
        public int MemberID { get; set; }
        public string FirstName { get; set; }

        public string LastName { get; set; }


        public int quantityLoan { get; set; }

        public string Address { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string password { get; set; }

        public int MemberRoleID { get; set; }
        public MemberRole MemberRole { get; set; }

        public ICollection<Loan> Loans { get; set; }

        public bool isDeleted { get; set; }
    }
}
