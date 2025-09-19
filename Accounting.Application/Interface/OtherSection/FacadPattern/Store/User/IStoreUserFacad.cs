using Accounting.Application.Interface.Store.User.RegisterUser.Commands;
using Accounting.Application.Services.Store.User.LoginUser.Commands;
using Accounting.Application.Interface.Store.User.Queries.GetUserAddressWithUserId;
using Accounting.Application.Interface.Store.User.Queries.StoreGetAllCountryProvinceCityAreaRoute;
using Accounting.Application.Interface.Store.User.Commands.StoreInsertUserAddress;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Store.User;

public interface IStoreUserFacad
{
    IRegisterUserServices RegisterUserServices { get; }
    LoginUserStoreService LoginUserStoreService { get; }
    IGetUserAddressWithUserIdService getUserAddressWithUserIdService { get; }
    IStoreGetAllCountryProvinceCityAreaRouteService storeGetAllCountryProvinceCityAreaRouteService { get; }
    IStoreInsertUserAddressService storeInsertUserAddressService { get; }
}