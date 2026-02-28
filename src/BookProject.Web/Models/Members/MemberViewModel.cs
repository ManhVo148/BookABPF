using BookProject.Model;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace BookProject.Web.Models.Member
{
    public class MemberViewModel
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
        public string MemberRoleName { get; set; }
    }
}
