using Accounting.Application.Interface.Application.Customer.Queries.GetAllCustomersWithVisitorId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Http;
using Stimulsoft.Blockly.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Common.Function;
using Accounting.Common.IdentityToolkit;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Printing;
using Accounting.Common.Helpers;
using Accounting.Common.Pagination;
using Accounting.Domain.Entities.UserManager;
using Accounting.Domain.Entities.Visitor;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Accounting.Application.Services.Application.Customer.Queries.GetAllCustomersWithVisitorId
{
    public class GetAllCustomersWithVisitorIdService(
        IDataBaseContext context,
        IHttpContextAccessor httpContextAccessor,
        IMapper mapper)
        : IGetAllCustomersWithVisitorIdService
    {
        private readonly IDataBaseContext _context = context;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly IMapper _mapper = mapper;

        public async Task<ResultDto<List<ResultGetAllCustomersWithVisitorIdDto>>> GetAllCustomersWithVisitorIdAsync(RequestGetAllCustomersWithVisitorIdDto request)
        {
            var visitorId = httpContextAccessor.HttpContext.GetLoggedInUserId();
            var customerRoleId = ConstantKeys.CustomerRoleId;
            var result = new ResultDto<List<ResultGetAllCustomersWithVisitorIdDto>>
            {
                IsSuccess = true,
                Message = ConstantKeys.ListMessageCorrectly
            };

            var query = _context.Users.AsNoTracking()
                .OrderByDescending(o => o.InsertDateTime)
                .Where(x => x.UserInRoles.Any(ur => ur.RoleId == customerRoleId))
                .Include(c => c.CustomerPlaceInfos)
                .AsQueryable();
            var searchTerm = request.ParameterSearch?.Trim();
            if (request.ShowOnlyVisitorCustomer)
            {
                query = query.Where(u => u.CreatorId == visitorId);
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(b => (b.FirstName + " " + b.LastName).Contains(searchTerm) ||
                                             b.PhoneNumber.Contains(searchTerm) ||
                                             b.NationalCode.Contains(searchTerm));
                }
            }
            else if (searchTerm is null || searchTerm.Length < 3)
            {
                result.Data = []; // new()
                return result;
            }
            else
            {
                query = query.Where(u => u.CreatorId == null || u.CreatorId == visitorId);
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(b => (b.FirstName + " " + b.LastName) == (searchTerm) ||
                                             b.PhoneNumber == searchTerm ||
                                             b.NationalCode == searchTerm);
                }
            }
            result.Data = await query.Select(s => new ResultGetAllCustomersWithVisitorIdDto()
            {
                CustomerId = s.Id,
                CreatorId = s.CreatorId,
                UpdateTime = s.UpdateDateTime,
                InsertDate = s.InsertDateTime,
                Gender = s.Gender,
                BirthDate = FunctionPublic.ConvertToPersianDateWithOutAt(s.BirthDate), //s.BirthDate,
                NationalityId = s.NationalityId,
                NationalCode = s.NationalCode,
                LastName = s.LastName,
                Email = s.Email,
                FirstName = s.FirstName,
                LanguageId = s.LanguageId,
                Mobile = s.PhoneNumber,
                PlaceInfoCount = s.CustomerPlaceInfos.Count,
                IsConfirm = s.IsConfirm,
                BalanceStatus = s.Status,
                CreditBalance = s.TotalCredit - s.TotalDebt
            }).ToPaged(request.Page, request.PageSize, out var totalRows).ToListAsync();
            result.ListCount = totalRows;
            return result;
        }
    }
}