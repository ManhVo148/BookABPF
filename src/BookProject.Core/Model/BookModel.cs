using Microsoft.AspNetCore.Http;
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
    public class BookModel
    {
        public int? bookID { get; set; }
        [Required(ErrorMessage = "Tên sách không được để trống")]
        [Display(Name = "Tiêu đề")]
        public string? bookTitle { get; set; }

        [Required(ErrorMessage = "Mô tả không được để trống")]
        [Display(Name = "Mô tả")]
        public string? description { get; set; }

        [Required(ErrorMessage = "Số lượng sách không được để trống")]
        [Display(Name = "Số lượng sách")]
        [AllowNull]
        public int quantity { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn hình ảnh")]
        [Display(Name = "Hình ảnh")]
        public IFormFile imageFile { get; set; }

        public string? imageURL { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên tác giả")]
        [Display(Name = "Tên tác giả")]
        public int AuthorID { get; set; }
        public Author Author { get; set; }


        [Required(ErrorMessage = "Vui lòng chọn thể loại")]
        [Display(Name = "Thể loại")]
        public int? categoryID { get; set; }

        public Category? Category { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn nhà xuất bản")]
        [Display(Name = "Nhà xuất bản")]
        public int PublisherID { get; set; }
        public Publisher Publisher { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập năm xuất bản")]
        [Display(Name = "Năm xuất bản")]
        public int YearPublished { get; set; }

        public ICollection<Loan> Loans { get; set; }

        [StringLength(20)]
        [Required(ErrorMessage = "Vui lòng nhập ISBN")]
        [Display(Name = "ÍBN")]
        public string ISBN { get; set; }
    }
}
