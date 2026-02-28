using Abp.Application.Services;
using BookProject.Application.Shared.Books.DTO.PublisherDTO;
using BookProject.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Service.ManagePublisher
{
    public interface IManagePublisherService:IApplicationService
    {
        Task<IEnumerable<GetPublisherViewDto>> listSelectPublisher();
        Task<CreatePublisherViewDto> createPublisher(CreatePublisherInput input);
        Task<EditPublisherViewDto> editPublisher(EditPublisherInput input);
        Task<bool> delePublisher(int id);
        Task<GetPublisherViewDto> FindPublisherId(int id);

        Task<int> getPublisherCount();
        Task<List<GetPublisherViewDto>> GetAllPublisher();
    }
}
