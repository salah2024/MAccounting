using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierInfo.Commands.UpdateSupplierInfo;
using Accounting.Application.Services.Supplier.SupplierInfo.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.PlaceManagement;
using Accounting.Domain.Entities.Supplier;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Supplier.SupplierInfo.Commands.UpdateSupplierInfo;

public class UpdateSupplierInfoService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IUpdateSupplierInfoService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    public async Task<ResultDto> UpdateSupplierInfo(UpdateSupplierInfoFrm request)
    {

        clsSupplierInfos supplierInfo = await _context.SupplierInfoses.Include(x => x.supplierInfoAddresses).FirstOrDefaultAsync(x => x.UserInfoId == request.UserInfoId);
        if (supplierInfo != null)
        {
            supplierInfo.BrandId = request.BrandId;
            supplierInfo.IsLegal = request.IsLegal;
            supplierInfo.RegisterCode = request.RegisterCode;
            supplierInfo.NationalCode = request.NationalCode;
            supplierInfo.EconomicCode = request.EconomicCode;
            supplierInfo.UpdaterId = _userId;
            supplierInfo.UpdateDateTime = _now;

            List<Guid?> lstCurrentUserFromOtherCallNumberId = supplierInfo.supplierInfoAddresses.Select(x => x.UserFromOtherCallNumberId).ToList();
            List<Guid?> lstUserFromOtherCallNumberId = request.lstUserInfoOtherCallNumbers.Select(x => x.UserFromOtherCallNumberId).ToList();

            List<Guid?> UserFromOtherCallNumberToRemove = lstCurrentUserFromOtherCallNumberId.Except(lstUserFromOtherCallNumberId).ToList();
            List<clsSupplierInfoAddresses> lstSupplierInfoAddressesToRemove = supplierInfo.supplierInfoAddresses
                .Where(x => UserFromOtherCallNumberToRemove.Contains(x.UserFromOtherCallNumberId)).ToList();
            ///
            ///مواردی که در لیست جدید نیستند را حذف میکنیم
            foreach (var item in lstSupplierInfoAddressesToRemove)
            {
                item.IsDeleted = true;
                item.DeleterId = _userId;
                item.RemoveDateTime = _now;
            }
            //مواردی که در درخواست جدید آمده است را درج میکنیم
            var UserFromOtherCallNumberToAdd = lstUserFromOtherCallNumberId.Except(lstCurrentUserFromOtherCallNumberId).ToList();
            if (UserFromOtherCallNumberToAdd.Count > 0)
            {
                List<UpdateSupplierInfoUserInfoOtherCallNumbersFrm> lstUserInfoOtherCallNumbers = request.lstUserInfoOtherCallNumbers
                    .Where(x => UserFromOtherCallNumberToAdd.Contains(x.UserFromOtherCallNumberId)).ToList();

                foreach (var item in lstUserInfoOtherCallNumbers)
                {
                    clsSupplierInfoAddresses supplierInfoAddress = new clsSupplierInfoAddresses
                    {
                        UserFromOtherCallNumberId = item.UserFromOtherCallNumberId,
                        SupplierInfoId = supplierInfo.ID,
                        Address = item.Address,
                        Phone = item.Phone,
                        CreatorId = _userId,
                        InsertDateTime = _now,
                    };
                    _context.SupplierInfoAddressess.Add(supplierInfoAddress);
                }
            }

            //موارد جدید که در 
            //OtherCallNumber
            //نیستند را درج میکنیم
            foreach (var item in request.lstUserInfoOtherCallNumbers)
            {
                if (item.UserFromOtherCallNumberId != null)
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
                    clsSupplierInfoAddresses supplierInfoAddress = new clsSupplierInfoAddresses
                    {
                        UserFromOtherCallNumberId = customerPlaceInfoOtherCallNumberID,
                        SupplierInfoId = supplierInfo.ID,
                        Address = item.Address,
                        Phone = item.Phone,
                        CreatorId = _userId,
                        InsertDateTime = _now,
                    };
                    _context.SupplierInfoAddressess.Add(supplierInfoAddress);
                }
            }
        }
        return new ResultDto
        {
            IsSuccess = true,
            Message = ConstantKeys.UpdateDoneSuccessfully
        };
    }
}
