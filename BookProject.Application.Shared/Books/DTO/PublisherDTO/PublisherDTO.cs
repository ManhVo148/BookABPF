using Abp.Application.Services.Dto;
using BookProject.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Application.Shared.Books.DTO.PublisherDTO
{
    public class PublisherDTO: EntityDto
    {
        public int PublisherId { get; set; }
        public string PublisherName { get; set; }
        public string PublisherAddress { get; set; }

        public string PublisherPhone { get; set; }

        public ICollection<Book> Books { get; set; }

        public bool isDeleted { get; set; }
    }
}
