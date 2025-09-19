using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Queries.GetToolsOnFormForDetails;
using Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetToolsOnformForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetToolsOnFormForDetails
{
    public class GetToolsOnFormForDetailsService : IGetToolsOnFormForDetailsService
    {
        private IDataBaseContext _context;

        public GetToolsOnFormForDetailsService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto<ResultGetToolsOnFormForDetailsDto> GetToolsOnFormForDetails(RequestGetToolsOnFormForDetailsDto request)
        {
            try
            {
                var SelectToolsOnForm = _context.ToolsOnForms.Where(t => t.ID == request.ToolsOnFormId).AsQueryable();
                if (SelectToolsOnForm.Count() !=0)
                {
                    var result = SelectToolsOnForm.Select(x => new ResultGetToolsOnFormForDetailsDto()
                    {
                        Name = x.Name,
                        Description = x.Description,
                        ToolsOnFormId = x.ID
                    }).FirstOrDefault();
                    return new ResultDto<ResultGetToolsOnFormForDetailsDto>()
                    {
                        IsSuccess = true,
                        Message = "The record found",
                        Data = result
                    };

                }
                else
                {
                    return new ResultDto<ResultGetToolsOnFormForDetailsDto>()
                    {
                        IsSuccess = false,
                        Message = "The record was not found",
                        Data = new ResultGetToolsOnFormForDetailsDto()
                    };
                }
            }
            catch
            {
                return new ResultDto<ResultGetToolsOnFormForDetailsDto>()
                {
                    IsSuccess = false,
                    Message = "Error In System",
                    Data = new ResultGetToolsOnFormForDetailsDto()
                };
            }
        }
    }
}
