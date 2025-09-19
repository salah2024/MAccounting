using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Commands.DeleteToolsOnForm;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Commands.InsertToolsOnForm;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Commands.UpdateToolsOnForm;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Queries.GetToolsOnForm;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Queries.GetToolsOnFormForDetails;
using Accounting.Application.Interface.UserSection.ToolsOnForm.Queries.GetToolsOnFormWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern
{
    public interface IToolsOnFormFacad
    {
        IGetAllToolsOnFormService GetAllToolsOnFormService { get; }
        IAddNewToolsOnFormService AddNewToolsOnFormService { get; }
        IUpdateToolsOnFormService UpdateToolsOnFormService { get; }
        IDeleteToolsOnFormService DeleteToolsOnFormService { get; }
        IGetToolsOnFormForDetailsService GetToolsOnFormForDetailsService { get;}
        IGetToolsOnFormWithIdService GetToolsOnFormWithIdService { get;}
    }
}
