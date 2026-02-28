using Abp.Application.Services;
using Abp.Domain.Repositories;
using BookProject.Model;
using Microsoft.Extensions.FileProviders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Service.logAction
{
    public class LogActionService : IApplicationService, ILogActionService
    {
        private readonly IRepository<LogActionBook> _log;
        public LogActionService(IRepository<LogActionBook> log)
        {
            _log = log;
        }


        public async Task<bool> createLogAction(int id, string userName, string roleName, string nameAction, string nameTable, string dataJson)
        {
            var newlog = new LogActionBook();
            newlog.createLog = DateTime.Now;
            newlog.nameActionLog = nameAction;
            newlog.nameTable = nameTable;
            newlog.roleUser = roleName;
            newlog.nameUser = userName; 
            newlog.DataJson = dataJson;
            newlog.userID = id;
            await _log.InsertAsync(newlog);
            return true;
        }
    }
}
