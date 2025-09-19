using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Commands.InsertToolsOnForm;
using Accounting.Application.Services.UserSection.ToolsOnForm.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.ToolsOnForm;

namespace Accounting.Application.Services.UserSection.ToolsOnForm.Commands.InsertToolsOnForm
{
    public class AddNewToolsOnFormService : IAddNewToolsOnFormService
    {
        private readonly IDataBaseContext _context;

        public AddNewToolsOnFormService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto<ResultAddNewToolsOnFormDto> AddNewToolsOnForm(NewToolsOnFormFrm request)
        {
            try
            {
                clsToolsOnForm toolsOnForm = new clsToolsOnForm()
                {
                    Name = request.Name,
                    Description = request.Description
                };
                _context.ToolsOnForms.Add(toolsOnForm);
                _context.SaveChanges();
                return new ResultDto<ResultAddNewToolsOnFormDto>()
                {
                    IsSuccess = true,
                    Message = "insert was done correctly",
                    Data = new ResultAddNewToolsOnFormDto()
                    {
                        ToolsOnFormId = toolsOnForm.ID
                    }
                };
            }
            catch (Exception e)
            {
                return new ResultDto<ResultAddNewToolsOnFormDto>()
                {
                    IsSuccess = false,
                    Message = "An error occurred while inserting",
                    Data = new ResultAddNewToolsOnFormDto()
                   
                };
            }
        }
    }
}
