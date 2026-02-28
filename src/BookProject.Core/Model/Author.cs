using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Model
{
    public class Author: Entity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AuthorId { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên tác giả")]
        [Display(Name = "Tên tác giả")]
        public string AuthorName { get; set; }

        public ICollection<Book> Books { get; set; }
        [AllowNull]
        public bool isDeleted { get; set; }
    }
}
