using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common;
using Accounting.Domain.Entities.UserManager;
using Accounting.Application.Interface.Store.User.Commands.StoreInsertUserAddress;

namespace Accounting.Application.Services.Store.User.Commands.StoreInsertUserAddress;

public class StoreInsertUserAddressService: IStoreInsertUserAddressService
{
    private readonly IDataBaseContext _context;
    public StoreInsertUserAddressService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultWithValidationDto<Guid> InsertUserAddress(RequestSaveUserAddressDto Request)
    {
        clsUserAddress userAddress = new clsUserAddress
        {
            UserInfoId = Request.UserId,
            Address = Request.Address,
            Order = 1,
            PhoneNumber = Request.Tel,
            PostalCode = Request.PostalCode,
        };
        string[] IdSplit = Request.RouteId.Split('_');
        if (IdSplit[1]=="prci")
        {
            userAddress.ProvinceCityId = Guid.Parse(IdSplit[0]);
            userAddress.AreaId = null;
            userAddress.RouteId = null;
        }
        else if (IdSplit[1] == "area")
        {
            userAddress.ProvinceCityId = null;
            userAddress.AreaId = Guid.Parse(IdSplit[0]); 
            userAddress.RouteId = null;
        }
        else if (IdSplit[1] == "route")
        {
            userAddress.ProvinceCityId = null;
            userAddress.AreaId = null; 
            userAddress.RouteId = Guid.Parse(IdSplit[0]);
        }
        _context.UserAddresses.Add(userAddress);
        _context.SaveChanges();
        return new ResultWithValidationDto<Guid>
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = userAddress.ID,
            Errors = new List<ValidatorCheck>(),
        };
    }
}
public class RequestSaveUserAddressDto
{
    public Guid UserId { get; set; }
    public string RouteId { get; set; }
    public string Tel { get; set; }
    public string PostalCode { get; set; }
    public string Address { get; set; }
    public string Reciever { get; set; }
}