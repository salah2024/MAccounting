using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.CreditLimitForCustomer.Commands.InsertNewCreditLimitForCustomer;
using Accounting.Application.Interface.UserSection.CreditLimitForCustomer.Queries.GetCreditLimitForCustomerActive;
using Accounting.Application.Services.UserSection.CreditLimitForCustomer.Commands.InsertNewRequestCreditLimitForCustomer;
using Accounting.Application.Services.UserSection.CreditLimitForCustomer.Queries.GetCreditLimitForCustomerActive;
using DbLogger.Core.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Users
{
    public class CreditLimitForCustomerFacad : ICreditLimitForCustomerFacad
    {
        private readonly IDataBaseContext _context;
        private readonly IAppLogService _appLogService;
        public CreditLimitForCustomerFacad(IDataBaseContext context, IAppLogService appLogService)
        {
            _context = context;
            _appLogService = appLogService;
        }

        private IInsertNewCreditLimitForCustomerService _insertNewCreditLimitForCustomerService;
        public IInsertNewCreditLimitForCustomerService insertNewCreditLimitForCustomerService
        {
            get
            {
                return _insertNewCreditLimitForCustomerService = _insertNewCreditLimitForCustomerService ?? new InsertNewCreditLimitForCustomerService(_context, _appLogService);
            }
        }

        private IGetCreditLimitForCustomerActiveService _getCreditLimitForCustomerActiveService;
        public IGetCreditLimitForCustomerActiveService getCreditLimitForCustomerActiveService
        {
            get
            {
                return _getCreditLimitForCustomerActiveService = _getCreditLimitForCustomerActiveService ?? new GetCreditLimitForCustomerActiveService(_context, _appLogService);
            }
        }
    }
}
