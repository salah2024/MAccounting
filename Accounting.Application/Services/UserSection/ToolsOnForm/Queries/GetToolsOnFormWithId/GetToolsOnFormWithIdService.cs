using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Queries.GetToolsOnFormWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetToolsOnFormWithId
{
    public class GetToolsOnFormWithIdService : IGetToolsOnFormWithIdService
    {
        private IDataBaseContext _context;

        public GetToolsOnFormWithIdService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto<ResultGetToolsOnFormWithIdDto> GetToolsOnFormWithId(RequestGetToolsOnFormWithIdDto request)
        {
            try
            {
                var SelectToolsOnForm = _context.ToolsOnForms.Where(t => t.ID == request.ToolsOnFormId).AsQueryable();
                if (SelectToolsOnForm.Count() != 0)
                {
                    var result = SelectToolsOnForm.Select(x => new ResultGetToolsOnFormWithIdDto()
                    {
                        Name = x.Name,
                        Description = x.Description,
                        
                    }).FirstOrDefault();
                    return new ResultDto<ResultGetToolsOnFormWithIdDto>()
                    {
                        IsSuccess = true,
                        Message = "The record found",
                        Data = result
                    };

                }
                else
                {
                    return new ResultDto<ResultGetToolsOnFormWithIdDto>()
                    {
                        IsSuccess = false,
                        Message = "The record was not found",
                        Data = new ResultGetToolsOnFormWithIdDto()
                    };
                }
            }
            catch
            {
                return new ResultDto<ResultGetToolsOnFormWithIdDto>()
                {
                    IsSuccess = false,
                    Message = "Error In System",
                    Data = new ResultGetToolsOnFormWithIdDto()
                };
            }
        }
    }
}
