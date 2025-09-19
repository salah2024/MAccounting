using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.Project.Commands.DeleteProject;
using Accounting.Application.Interface.Project.Commands.InsertNewProject;
using Accounting.Application.Interface.Project.Commands.UpdateProject;
using Accounting.Application.Interface.Project.Commands.UpdateProjectParent;
using Accounting.Application.Interface.Project.Queries;

namespace Accounting.Application.Interface.FacadPattern
{
    public interface IProjectFacad
    {
        IInsertNewProjectService InsertNewProjectService { get; }
        IGetAllProjectService GetAllProjectService { get; }
        IUpdateProjectService UpdateProjectService { get; }

        IDeleteProjectService DeleteProjectService { get; }
        IUpdateProjectParentService updateProjectParentService { get; }
    }
}
