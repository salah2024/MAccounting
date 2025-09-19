using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetAllUsersInSupplierForInsertSC;
using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetAllSupplierForSC;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.PlaceManagement;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllUsersInSupplierForInsertSC;

public class GetAllUsersInSupplierForInsertSCService(IDataBaseContext context) : IGetAllUsersInSupplierForInsertSCService
{
    private IDataBaseContext _context = context;
    public async Task<ResultDto<List<ResultGetAllUsersInSupplierForInsertSCDto>>> GetAllUsersInSupplierForInsertSC(RequestGetAllUsersInSupplierForInsertSCFrm request)
    {
        List<ResultGetAllUsersInSupplierForInsertSCDto> UsersInSupplier = await _context.CustomerPlaceInfoOtherCallNumbers.Include(x => x.CustomerPlaceInfo).ThenInclude(x => x.UserInfo)
            .Where(x => x.CustomerPlaceInfo.UserInfoId == request.UserInfoId)
            .Select(x => new ResultGetAllUsersInSupplierForInsertSCDto()
            {
                Id = x.ID,
                CustomerPlaceInfoId = x.CustomerPlaceInfoId,
                CustomerPlaceInfoName = x.CustomerPlaceInfo.Name,
                Name = x.CustomerPlaceInfo.UserInfo.FirstName + " " + x.CustomerPlaceInfo.UserInfo.LastName,
                Number = x.Number,
                PostId = x.PostId,
                PostName = x.Post.Name
            }).ToListAsync();

        return new ResultDto<List<ResultGetAllUsersInSupplierForInsertSCDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = UsersInSupplier,
            ListCount = UsersInSupplier.Count()
        };
    }
}