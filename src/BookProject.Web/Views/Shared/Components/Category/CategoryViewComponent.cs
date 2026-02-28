
using Abp.Domain.Repositories;
using BookProject.Application.Shared.Books.DTO.CategoryDTO;
using BookProject.Model;
using BookProject.Service.Category;
using BookProject.Service.ManagerCategory;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Book.Other
{
    public class CategoryViewComponent:ViewComponent
    {
 
        private readonly ICategoryService _categoryserivce;

        public CategoryViewComponent(ICategoryService categoryserivce)
        {

            _categoryserivce = categoryserivce;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            //var categories =await _categoryserivce.getlistCategory();
            //categories.Where(p => p.categoryDTO.Books.First().isDeleted == false);
            return View();
        }

    }
}
