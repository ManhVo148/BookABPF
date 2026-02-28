using Abp.Application.Services;
using Abp.Domain.Repositories;
using AutoMapper;
using BookProject.Application.Shared.Books.DTO.AuthorDTO;
using BookProject.Application.Shared.Books.DTO.BookDTO;
using BookProject.Application.Shared.Books.DTO.CategoryDTO;
using BookProject.Application.Shared.Books.DTO.PublisherDTO;
using BookProject.Model;

using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BookProject.Service.ManagerAuthor
{
    public class ManageAuthorService : IApplicationService, IManageAuthorService
    {
        private readonly IRepository<Author> _author;
        private readonly IMapper _mapper;
        public ManageAuthorService(IRepository<Author> author,  IMapper mapper )
        {
            _author = author;
            _mapper = mapper;
        }

        public async Task<List<GetAuthorViewDto>> GetAllAuthor()
        {
            var categories = await _author.GetAll()
                .Where(c => !c.isDeleted)
                .ToListAsync();

            return categories.Select(c => new GetAuthorViewDto
            {
                authorDTO = new AuthorDTO
                {
                    AuthorId = c.AuthorId,
                    AuthorName = c.AuthorName,
                }
            }).ToList();
        }

        public async Task<CreateAuthorViewDto> createAuthor(CreateAuthorInput input)
        {
            var author = _mapper.Map<Author>(input);
            await _author.InsertAsync(author);

            var authorDto = _mapper.Map<AuthorDTO>(author);
            return new CreateAuthorViewDto { authorDTO = authorDto };
        }

        public async Task<bool> deleAuthor(int id)
        {
            var author = await _author.GetAll().FirstOrDefaultAsync(p => p.AuthorId == id);
            if (author == null)
            {
                return false;
            }
            author.isDeleted = true;
            await _author.UpdateAsync(author);
            return true;
        }

        public async Task<EditAuthorViewDto> editAuthor(EditAuthorInput author)
        {
            var find = await _author.FirstOrDefaultAsync(p=>p.AuthorId==author.AuthorID);
            find.AuthorName = author.AuthorName;

            await _author.UpdateAsync(find);
            var authorDto = _mapper.Map<AuthorDTO>(find);
            return new EditAuthorViewDto { authorDTO = authorDto };
        }

    

        public async Task<IEnumerable<GetAuthorViewDto>> listSelectAuthor()
        {
            var author = await _author.GetAll().Where(p => p.isDeleted == false).ToArrayAsync();
            var authorDtos = _mapper.Map<IEnumerable<AuthorDTO>>(author);

            var getAuthorViewDto = authorDtos.Select(authordto => new GetAuthorViewDto { authorDTO = authordto }).ToList();

            return getAuthorViewDto;
        }

        public async Task<GetAuthorViewDto> GetAuthorById(int id)
        {
            var find = await _author.GetAll().FirstOrDefaultAsync(p => p.AuthorId == id);
            var authorDto = _mapper.Map<AuthorDTO>(find);
            return new GetAuthorViewDto { authorDTO = authorDto };
        }

        public async Task<int> getAuthorCount()
        {
            return _author.GetAllIncluding().Where(p => p.isDeleted == false).Count();
        }
    }
}
