using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Commands.UpdateToolsOnForm;
using Accounting.Application.Services.UserSection.ToolsOnForm.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.ToolsOnForm.Commands.UpdateToolsOnForm
{
    public class UpdateToolsOnFormService : IUpdateToolsOnFormService
    {
        private readonly IDataBaseContext _context;

        public UpdateToolsOnFormService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto UpdateToolsOnForm(UpdateToolsOnFormFrm request)
        {
            try
            {
                var SelectToolsOnForm = _context.ToolsOnForms.Where(t => t.ID == request.ToolsOnFormId).FirstOrDefault();
                if (SelectToolsOnForm != null)
                {
                    SelectToolsOnForm.Name = request.Name;
                    SelectToolsOnForm.Description = request.Description;
                    SelectToolsOnForm.UpdateDateTime = DateTime.Now;
                    _context.SaveChanges();
                    return new ResultDto()
                    {
                        IsSuccess = true,
                        Message = "Update was successful"
                    };
                }
                else
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = "An error occurred while updating"
                    };
                }
            }
            catch 
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "Error In System"
                };
            }
        }
    }
}
