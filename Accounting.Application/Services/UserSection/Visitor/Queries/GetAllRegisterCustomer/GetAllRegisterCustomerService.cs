using Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllRegisterCustomer;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetAllRegisterCustomer;

public class GetAllRegisterCustomerService : IGetAllRegisterCustomerService
{
    private IDataBaseContext _context;

    public GetAllRegisterCustomerService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllRegisterCustomerDto>> GetAllRegisterCustomer(RequestGetAllRegisterCustomerDto reqFrm)
    {
        int rowsCount = 0;
        List<ResultGetAllRegisterCustomerDto> result = new List<ResultGetAllRegisterCustomerDto>();
        if (reqFrm.FromDate == null && reqFrm.ToDate == null)
        {
            var qryResult = _context.Users.Include(c => c.CustomerPlaceInfos).Where(u => u.CreatorId == reqFrm.VisitorId)
                .Select(item => new ResultGetAllRegisterCustomerDto()
                {
                    CustomerId = item.Id,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    InsertDate = item.InsertDateTime,
                    Mobile = item.PhoneNumber,
                    Gender = item.Gender,
                    PlaceInfoCount = item.CustomerPlaceInfos.Count()
                }).OrderByDescending(x => x.InsertDate).AsQueryable();
            result = qryResult.ToPaged(reqFrm.Page, reqFrm.PageSize, out rowsCount).ToList();
        }
        else if (reqFrm.FromDate != null && reqFrm.ToDate == null)
        {
            var qryResult = _context.Users.Where(u => u.CreatorId == reqFrm.VisitorId && u.InsertDateTime >= reqFrm.FromDate)
                .Select(item => new ResultGetAllRegisterCustomerDto()
                {
                    CustomerId = item.Id,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    InsertDate = item.InsertDateTime
                }).OrderByDescending(x => x.InsertDate).AsQueryable();
            result = qryResult.ToPaged(reqFrm.Page, reqFrm.PageSize, out rowsCount).ToList();
        }
        else if (reqFrm.FromDate == null && reqFrm.ToDate != null)
        {
            var qryResult = _context.Users.Where(u => u.CreatorId == reqFrm.VisitorId && u.InsertDateTime < reqFrm.ToDate)
                .Select(item => new ResultGetAllRegisterCustomerDto()
                {
                    CustomerId = item.Id,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    InsertDate = item.InsertDateTime
                }).OrderByDescending(x => x.InsertDate).AsQueryable();
            result = qryResult.ToPaged(reqFrm.Page, reqFrm.PageSize, out rowsCount).ToList();
        }
        else if (reqFrm.FromDate != null && reqFrm.ToDate != null)
        {
            var qryResult = _context.Users.Where(u => u.CreatorId == reqFrm.VisitorId && (u.InsertDateTime >= reqFrm.FromDate && u.InsertDateTime < reqFrm.ToDate))
                .Select(item => new ResultGetAllRegisterCustomerDto()
                {
                    CustomerId = item.Id,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    InsertDate = item.InsertDateTime
                }).OrderByDescending(x => x.InsertDate).AsQueryable();
            result = qryResult.ToPaged(reqFrm.Page, reqFrm.PageSize, out rowsCount).ToList();
        }
        return new ResultDto<List<ResultGetAllRegisterCustomerDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            ListCount = rowsCount,
            Data = result
        };
    }
}