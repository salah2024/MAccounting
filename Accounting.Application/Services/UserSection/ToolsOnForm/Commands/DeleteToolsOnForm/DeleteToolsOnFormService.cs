using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Commands.DeleteToolsOnForm;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.ToolsOnForm.Commands.DeleteToolsOnForm
{
    public class DeleteToolsOnFormService : IDeleteToolsOnFormService
    {
        private readonly IDataBaseContext _context;

        public DeleteToolsOnFormService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto DeleteToolsOnForm(RequestDeleteToolsOnFormDto request)
        {
            try
            {
                var SelectToolsOnForm = _context.ToolsOnForms.Where(t => t.ID == request.ToolsOnFormId).FirstOrDefault();
                if (SelectToolsOnForm != null)
                {
                    SelectToolsOnForm.IsDeleted = true;
                    SelectToolsOnForm.RemoveDateTime = DateTime.Now;
                    _context.SaveChanges();
                    return new ResultDto()
                    {
                        IsSuccess = true,
                        Message = "Delete was successful"
                    };
                }
                else
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = "The record was not found"
                    };
                }
            }
            catch
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "An error occurred while deleting"
                };
            }
        }
    }
}
