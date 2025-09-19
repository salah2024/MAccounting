using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierInfo.Commands.InsertSupplierInfo;
using Accounting.Application.Services.Supplier.SupplierInfo.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.PlaceManagement;
using Accounting.Domain.Entities.Supplier;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.Supplier.SupplierInfo.Commands.InsertSupplierInfo;

public class InsertSupplierInfoService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IInsertSupplierInfoService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    public ResultDto<ResultInsertSupplierInfoDto> InsertSupplierInfo(NewSupplierInfoFrm request)
    {
        Guid supplierInfoId = Guid.NewGuid();
        clsSupplierInfos supplierInfo = new clsSupplierInfos
        {
            ID = supplierInfoId,
            UserInfoId = request.UserInfoId,
            BrandId = request.BrandId,
            IsLegal = request.IsLegal,
            RegisterCode = request.RegisterCode,
            NationalCode = request.NationalCode,
            EconomicCode = request.EconomicCode,
        };
        _context.SupplierInfoses.Add(supplierInfo);

        foreach (var item in request.lstUserInfoOtherCallNumbers)
        {
            clsSupplierInfoAddresses supplierInfoAddress = new clsSupplierInfoAddresses
            {
                SupplierInfoId = supplierInfoId,
                Address = item.Address,
                Phone = item.Phone,
                CreatorId = _userId,
                InsertDateTime = _now,
            };
            if (item.UserFromOtherCallNumberId != null)
            {
                supplierInfoAddress.UserFromOtherCallNumberId = item.UserFromOtherCallNumberId;
            }
            else
            {
                Guid customerPlaceInfoOtherCallNumberID = Guid.NewGuid();
                clsCustomerPlaceInfoOtherCallNumbers customerPlaceInfoOtherCallNumber = new clsCustomerPlaceInfoOtherCallNumbers
                {
                    ID = customerPlaceInfoOtherCallNumberID,
                    CustomerPlaceInfoId = item.CustomerPlaceInfoId,
                    Name = item.Name,
                    Number = item.Phone,
                    PostId = item.PostInPlaceTypeId,
                    CreatorId = _userId,
                    InsertDateTime = _now,
                };
                _context.CustomerPlaceInfoOtherCallNumbers.Add(customerPlaceInfoOtherCallNumber);
                supplierInfoAddress.UserFromOtherCallNumberId = customerPlaceInfoOtherCallNumberID;
            }
            _context.SupplierInfoAddressess.Add(supplierInfoAddress);
        }
        return new ResultDto<ResultInsertSupplierInfoDto>
        {
            Data = new ResultInsertSupplierInfoDto
            {
                supplierInfoId = supplierInfoId
            },
            IsSuccess = true,
            Message = ConstantKeys.InsertDoneSuccessfully
        };
    }
}
