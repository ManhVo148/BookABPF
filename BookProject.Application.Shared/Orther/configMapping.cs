using AutoMapper;
using BookProject.Application.Shared.Books.DTO.AuthorDTO;
using BookProject.Application.Shared.Books.DTO.BookDTO;
using BookProject.Application.Shared.Books.DTO.CategoryDTO;
using BookProject.Application.Shared.Books.DTO.LoanDTO;
using BookProject.Application.Shared.Books.DTO.MemberDTO;
using BookProject.Application.Shared.Books.DTO.PublisherDTO;
using BookProject.Model;


namespace BookProject.Orther
{
    public class configMapping : Profile
    {
        public configMapping()
        {
            CreateMap<Book, BookDTO>();
            CreateMap<Book,GetBookViewDto>();
            CreateMap<BookDTO, listbookPaginatedViewDto>();
            CreateMap<Book, listbookPaginatedViewDto>();
            CreateMap<Member, MemberDTO>();
            CreateMap<GetBookViewDto, Book>();
            CreateMap<CreateCategoryInput, Category>();
            CreateMap<EditCategoryInput, Category>();
            CreateMap<Category, CategoryDTO>();
            CreateMap<Author, AuthorDTO>();
            CreateMap<CreateAuthorInput, Author>();
            CreateMap<EditAuthorInput, Author>();
            CreateMap<Publisher, PublisherDTO>();
            CreateMap<CreatePublisherInput, Publisher>();
            CreateMap<EditPublisherInput, Publisher>();

            CreateMap<Member, MemberDTO>();
            CreateMap<CreateMemberInput, Member>();
            CreateMap<EditMemberInput, Member>();
           
            CreateMap<LoanDTO, GetLoanViewDto>();
            CreateMap<CreateLoanInput, Loan>();
            CreateMap<CreateSVLoanInput, Loan>();
            CreateMap<AcceptLoanInput, Loan>();
            CreateMap<Loan, LoanDTO>();

        }
    }
}
