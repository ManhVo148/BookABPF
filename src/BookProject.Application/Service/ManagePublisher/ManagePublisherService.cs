using Abp.Application.Services;
using Abp.Domain.Repositories;
using AutoMapper;
using BookProject.Application.Shared.Books.DTO.BookDTO;
using BookProject.Application.Shared.Books.DTO.CategoryDTO;
using BookProject.Application.Shared.Books.DTO.PublisherDTO;
using BookProject.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace BookProject.Service.ManagePublisher
{
    public class ManagePublisherService : IApplicationService, IManagePublisherService
    {
        private readonly IRepository<Publisher> _publisher;
        public readonly IMapper _mapper;
        public ManagePublisherService(IRepository<Publisher> publisher , IMapper mapper)
        {
            _publisher = publisher;
            _mapper = mapper;
        }
        public async Task<List<GetPublisherViewDto>> GetAllPublisher()
        {
            var publishers = await _publisher.GetAll()
                .Where(c => !c.isDeleted)
                .ToListAsync();

            return publishers.Select(c => new GetPublisherViewDto
            {
                publisherDTO = new PublisherDTO
                {
                    PublisherId = c.PublisherId,
                    PublisherName = c.PublisherName,
                    PublisherAddress = c.PublisherAdress,
                    PublisherPhone = c.PublisherPhone
                }
            }).ToList();
        }

        public async Task<CreatePublisherViewDto> createPublisher(CreatePublisherInput input)
        {
            var publisher =_mapper.Map<Publisher>(input);
            await _publisher.InsertAsync(publisher);
            var publisherDto = _mapper.Map<PublisherDTO>(publisher);
            return new CreatePublisherViewDto { publisherDTO=publisherDto};
        }

        public async Task<bool> delePublisher(int  id)
        {
            var find = await _publisher.GetAll().FirstOrDefaultAsync(p => p.PublisherId == id);
            if(find == null)
            {
                return false;
            }
            find.isDeleted = true;
            await _publisher.UpdateAsync(find);
            return true;
        }

        public async Task<EditPublisherViewDto> editPublisher(EditPublisherInput input)
        {
            var find = await _publisher.FirstOrDefaultAsync(p=>p.PublisherId==input.PublisherId);
            find.PublisherName = input.PublisherName;
            find.PublisherPhone = input.PublisherPhone;
            find.PublisherAdress = input.PublisherAddress;
            await _publisher.UpdateAsync(find);
            var publisherDto = _mapper.Map<PublisherDTO>(find);
            return new EditPublisherViewDto { publisherDTO=publisherDto};
        }

        public async Task<GetPublisherViewDto> FindPublisherId(int id)
        {
            var find =await _publisher.FirstOrDefaultAsync(p => p.PublisherId == id);
            var publisherDto= _mapper.Map<PublisherDTO>(find);
            return new GetPublisherViewDto { publisherDTO=publisherDto};
        }


        public async Task<IEnumerable<GetPublisherViewDto>> listSelectPublisher()
        {
            var publisher= await _publisher.GetAll().Where(p => p.isDeleted == false).ToArrayAsync();
            var publichserDtos = _mapper.Map<IEnumerable<PublisherDTO>>(publisher);

            var getPublisherViewDto = publichserDtos.Select(publichserDto => new GetPublisherViewDto { publisherDTO = publichserDto }).ToList();

            return getPublisherViewDto;
        }

        public async Task<int> getPublisherCount()
        {
            return _publisher.GetAllIncluding().Where(p => p.isDeleted == false).Count();
        }
    }
}
