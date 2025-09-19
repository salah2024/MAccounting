using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Commands.InsertNewStorehouse;
using Accounting.Application.Services.StorehouseSection.Storehouse.Forms.InsertNewStorehouse;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.StoreHouse;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StorehouseSection.Storehouse.Commands.InsertNewStorehouse;

public class InsertNewStorehouseService(IDataBaseContext context) : IInsertNewStorehouseService
{
    private readonly IDataBaseContext _context = context;

    public ResultDto<ResultInsertNewStorehouseDto> InsertNewStorehouse(NewStorehouseFrm request)
    {
        Guid StorehouseId = Guid.NewGuid();
        clsStorehouse Storehouse = new clsStorehouse
        {
            ID = StorehouseId,
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
        };
        _context.Storehouses.Add(Storehouse);

        clsStorehouseAddress StorehouseAddress = new clsStorehouseAddress
        {
            RouteId = request.RouteId,
            Address = request.Address,
            Lang = request.Lang,
            Lat = request.Lat,
            PostalCode = request.PostalCode,
            Tel = request.Tel,
            StorehouseId = StorehouseId,
        };
        _context.StorehouseAddresses.Add(StorehouseAddress);
        _context.SaveChanges();

        string strMessage = "insert was done correctly";
        ResultInsertNewStorehouseDto Result = new ResultInsertNewStorehouseDto
        {
            StorehouseId = Storehouse.ID
        };
        return new ResultDto<ResultInsertNewStorehouseDto>
        {
            Data = Result,
            IsSuccess = true,
            Message = strMessage
        };
    }
}