using Abp.Application.Services;
using BookProject.Application.Shared.Books.DTO.BookDTO;
using BookProject.Application.Shared.Books.DTO.CategoryDTO;
using BookProject.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Service.ManagerCategory
{
    public interface IManageCategoryService:IApplicationService
    {
        Task<IEnumerable<GetCategoryViewDto>> listSelectCategory();
        Task<CreateCategoryViewDto> createCategory(CreateCategoryInput input);
        Task<EditCategoryViewDto> editCategory(EditCategoryInput input);
        Task<bool> deleCategory(int id);

        Task<GetCategoryViewDto> getCategoryById(int id);

        Task<int> getCategoryCount();

        Task<List<GetCategoryViewDto>> GetAllCategoriesAsync();

    }
}
