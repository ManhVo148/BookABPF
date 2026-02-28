using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;


namespace BookProject.Model
{
    public class Book:Entity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BookID { get; set; }

        [Required(ErrorMessage = "Tên sách không được để trống")]
        [Display(Name = "Tên sách")]
        [StringLength(255)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Mô tả không được để trống")]
        [Display(Name = "Mô tả")]
        public string? description { get; set; }


        [Required(ErrorMessage = "Số lượng không được để trống")]
        [Display(Name = "Tổng số lượng sách")]
        [AllowNull]
        public int quantity { get; set; }


        [Required(ErrorMessage = "Vui lòng chọn hình ảnh")]
        [Display(Name = "Hình ảnh")]
        public string? image { get; set; }

        [Required]
        public int AuthorID { get; set; }
        [ForeignKey("AuthorID")]
        public Author Author { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thể loại")]
        [Display(Name = "Thể loại")]
        public int CategoryID { get; set; }

        [ForeignKey("CategoryID")]
        public Category Category { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn nhà xuất bản")]
        [Display(Name = "Nhà xuất bản")]
        public int PublisherID { get; set; }
        [ForeignKey("PublisherID")]
        public Publisher Publisher { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập năm xuất bản")]
        [Display(Name = "Năm xuất bản")]
        public int YearPublished { get; set; }
        
        public ICollection<Loan> Loans { get; set; }

        [StringLength(20)]
        [Required(ErrorMessage = "Vui lòng nhập ISBN")]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; }

        [AllowNull]
        public bool isDeleted { get; set; }

    }
}
