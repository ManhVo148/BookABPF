using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Model
{
    public class MemberLoanBookModel
    {
        public Member Member { get; set; }

        public List<Model.Book> listBook {  get; set; }
    }
}
