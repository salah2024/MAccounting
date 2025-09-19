using Accounting.Application.Interface.OtherSection.FacadPattern.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.Application.Pwa.Customer.Queries.DoesMobileExist;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Application.Pwa.Customer.Queries.GetCustomerInfoWithMobileNumber;
using Accounting.Application.Interface.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceWithCustomerPlaceId;
using Accounting.Application.Services.Application.Pwa.Customer.Queries.DoesMobileExist;
using Accounting.Application.Services.Application.Pwa.Customer.Queries.GetCustomerInfoWithMobileNomber;
using Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceWithCustomerPlaceId;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceRacoWithCustomerPlaceId;
using Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceRacoWithCustomerPlaceId;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Application
{
    public class PwaFacad(
        IDataBaseContext context,
        IHttpContextAccessor httpContextAccessor) : IPwaFacad
    {
        private readonly IDataBaseContext _context = context;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private IGetCustomerInfoWithMobileNumberService _getCustomerInfoWithMobileNumberService;

        public IGetCustomerInfoWithMobileNumberService getCustomerInfoWithMobileNumberService
        {
            get
            {
                return _getCustomerInfoWithMobileNumberService = _getCustomerInfoWithMobileNumberService ??
                                                                 new GetCustomerInfoWithMobileNumberService(_context, _httpContextAccessor);
            }
        }

        private IGetCustomerPlaceWithCustomerPlaceIdService _getCustomerPlaceWithCustomerPlaceIdService;

        public IGetCustomerPlaceWithCustomerPlaceIdService getCustomerPlaceWithCustomerPlaceIdService
        {
            get
            {
                return _getCustomerPlaceWithCustomerPlaceIdService = _getCustomerPlaceWithCustomerPlaceIdService ??
                                                                     new GetCustomerPlaceWithCustomerPlaceIdService(
                                                                         _context);
            }
        }

        private IDoesMobileExistService _doesMobileExistService;
        public IDoesMobileExistService doesMobileExistService
        {
            get
            {
                return _doesMobileExistService = _doesMobileExistService ?? new DoesMobileExistService(_context, _httpContextAccessor);
            }
        }

        private IGetCustomerPlaceRacoWithCustomerPlaceIdService? _getCustomerPlaceRacoWithCustomerPlaceIdService;
        public IGetCustomerPlaceRacoWithCustomerPlaceIdService GetCustomerPlaceRacoWithCustomerPlaceIdService => _getCustomerPlaceRacoWithCustomerPlaceIdService ??= new GetCustomerPlaceRacoWithCustomerPlaceIdService(_context);
    }
}
