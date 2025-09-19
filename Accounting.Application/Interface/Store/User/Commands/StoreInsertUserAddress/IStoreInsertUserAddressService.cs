using Accounting.Application.Services.Store.User.Commands.StoreInsertUserAddress;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.User.Commands.StoreInsertUserAddress;

public interface IStoreInsertUserAddressService
{
    ResultWithValidationDto<Guid> InsertUserAddress(RequestSaveUserAddressDto Request);
}