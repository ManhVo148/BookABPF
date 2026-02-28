using System.ComponentModel.DataAnnotations.Schema;
using System;

namespace BookProject.Web.Models.NewFolder
{
    public class LoanViewModel
    {
        public int LoanID { get; set; }

        public int BookID { get; set; }

        public string Tittle { get; set; }  

        public int MemberID { get; set; }
        public string MemberName { get; set; }
        public string image { get; set; }

        public DateTime LoanDate { get; set; }

        public DateTime? ReturnDate { get; set; }
        public bool status { get; set; }
      
    }
}
