using Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetFullNameCustomerWithCustomerId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceWithCustomerPlaceId;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfoWithCustomerId;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetFullNameCustomerWithCustomerId
{
    public class GetFullNameCustomerWithCustomerIdService(IDataBaseContext context)
        : IGetFullNameCustomerWithCustomerIdService
    {
        private IDataBaseContext _context = context;
        public async Task<ResultDto<string>> GetFullNameCustomerWithCustomerIdAsync(Guid customerId)
        {
            var result = new ResultDto<string>();

            var userFullName = await _context.Users
                .Where(u => u.Id == customerId)
                .Where(x => x.CreatorId != null)
                .Select(item => item.FirstName + " " + item.LastName)
                .FirstOrDefaultAsync();

            if (userFullName != null)
            {
                result.Data = userFullName;
                result.IsSuccess = true;
                result.Message = "Full name retrieved successfully.";
            }
            else
            {
                result.IsSuccess = false;
                result.Message = "User not found.";
                result.Data = string.Empty;
            }

            return result;
        }
    }
}
