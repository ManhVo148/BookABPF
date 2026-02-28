using Abp.Application.Services;
using Abp.Domain.Repositories;
using BookProject.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Service.Category
{
    public class CategoryService:IApplicationService, ICategoryService
    {
        //private readonly IRepository<Model.Category> _category;
 

        //public CategoryService(IRepository<Model.Category> category ) {
        //    _category = category;
 
        //}

        //public async Task<IQueryable<Model.Category>> getlistCategory()
        //{
        //    var cate = _category.GetAllIncluding(p => p.Books).Where(p => p.isDeleted == false && p.Books.First().isDeleted == false);
        //    return cate;
        //}

    }
}
