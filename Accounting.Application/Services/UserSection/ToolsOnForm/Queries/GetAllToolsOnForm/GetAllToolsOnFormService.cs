using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Queries;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Queries.GetToolsOnForm;
using Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetAllToolsOnForm;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;

namespace Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetAllToolsOnForm
{
    public class GetAllToolsOnFormService : IGetAllToolsOnFormService
    {
        private readonly IDataBaseContext _context;

        public GetAllToolsOnFormService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto<List<ResultAllToolsOnFormDto>> GetAllToolsOnForm(RequestAllToolsOnFormDto request)
        {
            try
            {
                int rowsCount = 0;
                var qurAllToolsOnForm = _context.ToolsOnForms.AsQueryable();
                if (qurAllToolsOnForm.Count() != 0)
                {
                    var result = qurAllToolsOnForm.Select(f => new ResultAllToolsOnFormDto()
                    {
                        Name = f.Name,
                        Description = f.Description
                    }).ToPaged(request.Page, request.PageSize, out rowsCount).ToList();
                    return new ResultDto<List<ResultAllToolsOnFormDto>>()
                    {
                        IsSuccess = true,
                        Message = "The list was returned correctly",
                        Data = result,
                        ListCount = rowsCount
                    };
                }
                else
                {
                    return new ResultDto<List<ResultAllToolsOnFormDto>>()
                    {
                        IsSuccess = false,
                        Message = "The record was not found",
                        Data = new List<ResultAllToolsOnFormDto>(),
                        ListCount = rowsCount
                    };
                }
            }
            catch
            {
                return new ResultDto<List<ResultAllToolsOnFormDto>>()
                {
                    IsSuccess = false,
                    Message = "An error occurred while listing",
                    Data = new List<ResultAllToolsOnFormDto>(),
                    ListCount = 0
                };
            }

        }
    }
}
