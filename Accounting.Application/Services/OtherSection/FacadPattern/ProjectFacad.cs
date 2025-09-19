using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.Context;
using Accounting.Application.Interface.FacadPattern;
using Accounting.Application.Interface.Project.Commands.DeleteProject;
using Accounting.Application.Interface.Project.Commands.InsertNewProject;
using Accounting.Application.Interface.Project.Commands.UpdateProject;
using Accounting.Application.Interface.Project.Commands.UpdateProjectParent;
using Accounting.Application.Interface.Project.Queries;
using Accounting.Application.Services.Project.Commands.DeleteProject;
using Accounting.Application.Services.Project.Commands.InsertNewProject;
using Accounting.Application.Services.Project.Commands.UpdateProject;
using Accounting.Application.Services.Project.Commands.UpdateProjectParent;
using Accounting.Application.Services.Project.Queries;

namespace Accounting.Application.Services.FacadPattern
{
    public class ProjectFacad : IProjectFacad
    {
        private IDataBaseContext _context;

        public ProjectFacad(IDataBaseContext context)
        {
            _context = context;
           
        }
        private IInsertNewProjectService _InsertNewProjectService;
        public IInsertNewProjectService InsertNewProjectService
        {
            get
            {
                return _InsertNewProjectService ?? new InsertNewProjectService(_context);
            }
        }

        private IGetAllProjectService _GetAllProjectService;
        public IGetAllProjectService GetAllProjectService
        {
            get
            {
                return _GetAllProjectService ?? new GetAllProjectService(_context);
            }
        }

        private IUpdateProjectService _UpdateProjectService;
        public IUpdateProjectService UpdateProjectService
        {
            get
            {
                return _UpdateProjectService ?? new UpdateProjectService(_context);
            }
        }

        private IDeleteProjectService _DeleteProjectService;
        public IDeleteProjectService DeleteProjectService
        {
            get
            {
                return _DeleteProjectService ?? new DeleteProjectService(_context);
            }
        }

        private IUpdateProjectParentService _updateProjectParentService;
        public IUpdateProjectParentService updateProjectParentService
        {
            get
            {
                return _updateProjectParentService ?? new UpdateProjectParentService(_context);
            }
        }
    }
}
