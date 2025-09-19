using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Commands.DeleteToolsOnForm;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Commands.InsertToolsOnForm;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Commands.UpdateToolsOnForm;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Queries.GetToolsOnForm;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Queries.GetToolsOnFormForDetails;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Queries.GetToolsOnFormWithId;
using Accounting.Application.Services.UserSection.ToolsOnForm.Commands.DeleteToolsOnForm;
using Accounting.Application.Services.UserSection.ToolsOnForm.Commands.InsertToolsOnForm;
using Accounting.Application.Services.UserSection.ToolsOnForm.Commands.UpdateToolsOnForm;
using Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetAllToolsOnForm;
using Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetToolsOnFormForDetails;
using Accounting.Application.Services.UserSection.ToolsOnForm.Queries.GetToolsOnFormWithId;

namespace Accounting.Application.Services.OtherSection.FacadPattern
{
    public class ToolsOnFormFacad : IToolsOnFormFacad
    {
        private readonly IDataBaseContext _context;

        public ToolsOnFormFacad(IDataBaseContext context)
        {
            _context = context;
        }
        private IGetAllToolsOnFormService _GetAllToolsOnFormService;
        public IGetAllToolsOnFormService GetAllToolsOnFormService
        {
            get
            {
                return _GetAllToolsOnFormService ?? new GetAllToolsOnFormService(_context);
            }
        }

        private IAddNewToolsOnFormService _AddNewToolsOnFormService;
        public IAddNewToolsOnFormService AddNewToolsOnFormService
        {
            get
            {
                return _AddNewToolsOnFormService ?? new AddNewToolsOnFormService(_context);
            }
        }

        private IUpdateToolsOnFormService _UpdateToolsOnFormService;
        public IUpdateToolsOnFormService UpdateToolsOnFormService
        {
            get
            {
                return _UpdateToolsOnFormService ?? new UpdateToolsOnFormService(_context);
            }
        }

        private IDeleteToolsOnFormService _DeleteToolsOnFormService;
        public IDeleteToolsOnFormService DeleteToolsOnFormService
        {
            get
            {
                return _DeleteToolsOnFormService ?? new DeleteToolsOnFormService(_context);
            }
        }

        private IGetToolsOnFormForDetailsService _GetToolsOnFormForDetailsService;
        public IGetToolsOnFormForDetailsService GetToolsOnFormForDetailsService
        {
            get
            {
                return _GetToolsOnFormForDetailsService ?? new GetToolsOnFormForDetailsService(_context);
            }
        }

        private IGetToolsOnFormWithIdService _GetToolsOnFormWithIdService;
        public IGetToolsOnFormWithIdService GetToolsOnFormWithIdService
        {
            get
            {
                return _GetToolsOnFormWithIdService ?? new GetToolsOnFormWithIdService(_context);
            }
        }
    }
}
