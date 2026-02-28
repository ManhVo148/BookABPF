using BookProject.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Application.Shared.Books.DTO.PublisherDTO
{
    public class CreatePublisherInput
    {
 
        public string PublisherName { get; set; }
        public string PublisherAdress { get; set; }

        public string PublisherPhone { get; set; }
        [AllowNull]
        public bool isDeleted { get; set; }

    }
}
