using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.Application.Pwa.Customer.Queries.DoesMobileExist;
using Accounting.Application.Interface.Application.Pwa.Customer.Queries.GetCustomerInfoWithMobileNumber;
using Accounting.Application.Interface.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceRacoWithCustomerPlaceId;
using Accounting.Application.Interface.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceWithCustomerPlaceId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Application
{
    public interface IPwaFacad
    {
        IGetCustomerInfoWithMobileNumberService getCustomerInfoWithMobileNumberService { get; }
        IGetCustomerPlaceWithCustomerPlaceIdService getCustomerPlaceWithCustomerPlaceIdService { get; }
        IDoesMobileExistService doesMobileExistService { get; }
        IGetCustomerPlaceRacoWithCustomerPlaceIdService GetCustomerPlaceRacoWithCustomerPlaceIdService { get;}
    }
}
