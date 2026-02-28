using Abp.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Service.logAction
{
    public interface ILogActionService: IApplicationService
    {
        Task<bool> createLogAction(int id, string userName, string roleName, string nameAction, string nameTable, string dataJson);
    }
}
