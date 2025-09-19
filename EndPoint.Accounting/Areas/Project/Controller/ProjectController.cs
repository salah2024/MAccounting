using Accounting.Application.Interface.OtherSection.FacadPattern;
using Accounting.Application.Services.Project.Commands.DeleteProject;
using Accounting.Application.Services.Project.Commands.InsertNewProject;
using Accounting.Application.Services.Project.Forms;
using Accounting.Application.Services.Project.Queries;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Project
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private IProjectFacad _projectFacad;

        public ProjectController(IProjectFacad projectFacad)
        {
            _projectFacad = projectFacad;
        }
        [HttpPost]
        [Route("InsertNewProject")]
        public ActionResult InsertNewProject(NewProjectFrm reqFrm)
        {
          ResultDto<ResultInsertNewProjectDto> result = _projectFacad.InsertNewProjectService.InsertNewProject(reqFrm);
          return new JsonResult(result);
        }
        [HttpPost]
        [Route("GetAllProject")]
        public ActionResult GetAllProject(RequestGetAllProjectDto Request)
        {
            Request.Page = Request.Page == 0 ? 1 : Request.Page;
            Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
            ResultDto<List<ResultGetAllProjectDto>> result = _projectFacad.GetAllProjectService.GetAllProject(Request);
            return new JsonResult(result);
        }
        [HttpPost]
        [Route("UpdateProject")]
        public ActionResult UpdateProject(UpdateProjectFrm reqFrm)
        {
            ResultDto result = _projectFacad.UpdateProjectService.UpdateProject(reqFrm);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("UpdateProjectParent")]
        public ActionResult UpdateProjectParent(UpdateProjectParentFrm reqFrm)
        {
            ResultDto result = _projectFacad.updateProjectParentService.UpdateProjectParent(reqFrm);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("DeleteProject")]
        public ActionResult DeleteProject(RequestDeleteProjectDto request)
        {
            ResultDto result = _projectFacad.DeleteProjectService.DeleteProject(request);
            return new JsonResult(result);

        }
    }
}
