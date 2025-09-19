using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Supplier.SupplierInfo;
using Accounting.Application.Interface.Supplier.SupplierInfo.Commands.DeleteSupplierInfo;
using Accounting.Application.Interface.Supplier.SupplierInfo.Commands.InsertSupplierInfo;
using Accounting.Application.Interface.Supplier.SupplierInfo.Commands.UpdateSupplierInfo;
using Accounting.Application.Interface.Supplier.SupplierInfo.Queries.GetCustomerPlaceInfoForSupplierTask;
using Accounting.Application.Interface.Supplier.SupplierInfo.Queries.GetSupplierInfoWithUserInfoId;
using Accounting.Application.Interface.Supplier.SupplierInfo.Queries.GetUserFromOtherCallNumbersForInsert;
using Accounting.Application.Services.Supplier.SupplierInfo.Commands.DeleteSupplierInfo;
using Accounting.Application.Services.Supplier.SupplierInfo.Commands.InsertSupplierInfo;
using Accounting.Application.Services.Supplier.SupplierInfo.Commands.UpdateSupplierInfo;
using Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetCustomerPlaceInfoForSupplierTask;
using Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetPostInPlaceTypeForSupplierTask;
using Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetSupplierInfoWithUserInfoId;
using Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetUserFromOtherCallNumbersForInsert;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Supplier.SupplierInfo;

public class SupplierInfoFacad(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : ISupplierInfoFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;

    private IGetPostInPlaceTypeForSupplierTaskService _getPostInPlaceTypeForSupplierTaskService;
    public IGetPostInPlaceTypeForSupplierTaskService getPostInPlaceTypeForSupplierTaskService
    {
        get
        {
            return _getPostInPlaceTypeForSupplierTaskService = _getPostInPlaceTypeForSupplierTaskService ?? new GetPostInPlaceTypeForSupplierTaskService(_context, _httpContextAccessor);
        }
    }

    private IGetCustomerPlaceInfoForSupplierTaskService _getCustomerPlaceInfoForSupplierTaskService;
    public IGetCustomerPlaceInfoForSupplierTaskService getCustomerPlaceInfoForSupplierTaskService
    {
        get
        {
            return _getCustomerPlaceInfoForSupplierTaskService = _getCustomerPlaceInfoForSupplierTaskService ?? new GetCustomerPlaceInfoForSupplierTaskService(_context);
        }
    }

    private IInsertSupplierInfoService _insertSupplierInfoService;
    public IInsertSupplierInfoService insertSupplierInfoService
    {
        get
        {
            return _insertSupplierInfoService = _insertSupplierInfoService ?? new InsertSupplierInfoService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IUpdateSupplierInfoService _updateSupplierInfoService;
    public IUpdateSupplierInfoService updateSupplierInfoService
    {
        get
        {
            return _updateSupplierInfoService = _updateSupplierInfoService ?? new UpdateSupplierInfoService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IDeleteSupplierInfoService _deleteSupplierInfoService;
    public IDeleteSupplierInfoService deleteSupplierInfoService
    {
        get
        {
            return _deleteSupplierInfoService = _deleteSupplierInfoService ?? new DeleteSupplierInfoService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetUserFromOtherCallNumbersForInsertService _getUserFromOtherCallNumbersForInsertService;
    public IGetUserFromOtherCallNumbersForInsertService getUserFromOtherCallNumbersForInsertService
    {
        get
        {
            return _getUserFromOtherCallNumbersForInsertService = _getUserFromOtherCallNumbersForInsertService ?? new GetUserFromOtherCallNumbersForInsertService(_context);
        }
    }

    private IGetSupplierInfoWithUserInfoIdService _getSupplierInfoWithUserInfoIdService;
    public IGetSupplierInfoWithUserInfoIdService getSupplierInfoWithUserInfoIdService
    {
        get
        {
            return _getSupplierInfoWithUserInfoIdService = _getSupplierInfoWithUserInfoIdService ?? new GetSupplierInfoWithUserInfoIdService(_context);
        }
    }
}
