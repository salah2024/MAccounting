using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierInfo.Queries.GetUserFromOtherCallNumbersForInsert;
using Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetCustomerPlaceInfoForSupplierTask;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using Stimulsoft.Blockly.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Supplier.SupplierInfo.Queries.GetUserFromOtherCallNumbersForInsert;

public class GetUserFromOtherCallNumbersForInsertService(IDataBaseContext context) : IGetUserFromOtherCallNumbersForInsertService
{
    private IDataBaseContext _context = context;
    public async Task<ResultDto<List<ResultGetUserFromOtherCallNumbersForInsertDto>>> GetUserFromOtherCallNumbersForInsert(RequestGetUserFromOtherCallNumbersForInsertDto request)
    {
        List<ResultGetUserFromOtherCallNumbersForInsertDto> UserFromOtherCallNumbers = await _context.CustomerPlaceInfoOtherCallNumbers.Include(x => x.Post)
            .Where(x => x.CustomerPlaceInfoId == request.CustomerPlaceInfoId)
            .Select(x => new ResultGetUserFromOtherCallNumbersForInsertDto()
            {
                Id = x.ID,
                Name = x.Name,
                PostName = x.Post.Name
            }).ToListAsync();

        return new ResultDto<List<ResultGetUserFromOtherCallNumbersForInsertDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = UserFromOtherCallNumbers,
            ListCount = UserFromOtherCallNumbers.Count()
        };
    }
}