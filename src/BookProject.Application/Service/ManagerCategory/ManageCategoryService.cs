using Abp.Application.Services;
using Abp.Domain.Repositories;
using AutoMapper;
using BookProject.Application.Shared.Books.DTO.AuthorDTO;
using BookProject.Application.Shared.Books.DTO.BookDTO;
using BookProject.Application.Shared.Books.DTO.CategoryDTO;
using BookProject.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Service.ManagerCategory
{
    public class ManageCategoryService : IApplicationService, IManageCategoryService
    {
        private readonly IRepository<Model.Category> _category;
        private readonly IMapper _mapper;
        public ManageCategoryService(IRepository<Model.Category> category,   IMapper mapper)
        {

            _category = category;
            _mapper = mapper;
        }

        public async Task<List<GetCategoryViewDto>> GetAllCategoriesAsync()
        {
            var categories = await _category.GetAll()
                .Where(c => !c.isDeleted)
                .ToListAsync();

            return categories.Select(c => new GetCategoryViewDto
            {
                categoryDTO = new CategoryDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Books = c.Books,
                    isDeleted = c.isDeleted
                }
            }).ToList();
        }


        public async Task<CreateCategoryViewDto> createCategory(CreateCategoryInput input)
        {
            var cate = _mapper.Map<Model.Category>(input);

            await _category.InsertAsync(cate);

            var cateDto = _mapper.Map<CategoryDTO>(cate);
            return new CreateCategoryViewDto { categoryDTO= cateDto};
        }

        public async Task<bool> deleCategory(int id)
        {
            var find = await _category.GetAllIncluding().FirstOrDefaultAsync(p => p.CategoryId == id);

            find.isDeleted = true;
            await _category.UpdateAsync(find);
            return true;
        }

        public async Task<EditCategoryViewDto> editCategory(EditCategoryInput input)
        {
            var cate = _mapper.Map<Model.Category>(input);

            var find = await _category.FirstOrDefaultAsync(p=>p.CategoryId==cate.CategoryId);
            find.CategoryName = cate.CategoryName;
            await _category.UpdateAsync(find);

            var cateDto = _mapper.Map<CategoryDTO>(find);
            return new EditCategoryViewDto { categoryDTO= cateDto };
        }

    
        public async Task<GetCategoryViewDto> getCategoryById(int id)
        {
            var cate = await _category.GetAllIncluding()
                     .FirstOrDefaultAsync(p => p.CategoryId == id);

            if (cate == null)
            {
                return null;
            }

            var cateDto = _mapper.Map<CategoryDTO>(cate);
            return new GetCategoryViewDto { categoryDTO = cateDto };
        }

        public async Task<int> getCategoryCount()
        {
            return _category.GetAllIncluding().Where(p => p.isDeleted == false).Count();
        }
        
        public async Task<IEnumerable<GetCategoryViewDto>> listSelectCategory()
        {
            var category = await _category.GetAll().Where(p => p.isDeleted == false).ToArrayAsync();
            var categoryDtos = _mapper.Map<IEnumerable<CategoryDTO>>(category);

            var getCategoryViewDto = categoryDtos.Select(categorydto => new GetCategoryViewDto { categoryDTO = categorydto }).ToList();
            return getCategoryViewDto;
        }
    }
}
