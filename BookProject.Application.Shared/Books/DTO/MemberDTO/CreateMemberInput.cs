using BookProject.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Application.Shared.Books.DTO.MemberDTO
{
    public class CreateMemberInput
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }


        public int quantityLoan { get; set; }

        public string Address { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string password { get; set; }

        public int MemberRoleID { get; set; }

        public bool isDeleted { get; set; }
    }
}
