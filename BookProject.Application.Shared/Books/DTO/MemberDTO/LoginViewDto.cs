using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Application.Shared.Books.DTO.MemberDTO
{
    public class LoginViewDto
    {
        public MemberDTO memberDTO { get; set; }

        public string email { get; set; }

        public string password { get; set; }
    }
}
