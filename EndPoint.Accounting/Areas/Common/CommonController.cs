using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Common;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Forms.InsertNewBaseInfo;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfo;
using Accounting.Application.Services.Common.GetAllOffType;
using Accounting.Application.Services.Common.GetAllRolesCommon;
using Accounting.Application.Services.Common.GetAllUserGroupSelectedInAccountingHeadUserGroup;
using Accounting.Application.Services.Common.GetProfitRatePercentageDefault;
using Accounting.Application.Services.OtherSection.FacadPattern.BaseInfo;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Common
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommonController(ICommonFacad CommonFacad) : ControllerBase
    {
        private readonly ICommonFacad _CommonFacad = CommonFacad;

        [HttpPost]
        [Route("GetAllUserGroupSelectedInAccountingHeadUserGroup")]
        public ActionResult GetAllUserGroupSelectedInAccountingHeadUserGroup(RequestGetAllUserGroupSelectedInAccountingHeadUserGroupDto Request)
        {
            ResultDto<List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupDto>> result =
                _CommonFacad.getAllUserGroupSelectedInAccountingHeadUserGroupService.GetAllUserGroupSelectedInAccountingHeadUserGroup(Request);
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("GetProfitRatePercentageDefault")]
        public async Task<ActionResult> GetProfitRatePercentageDefault()
        {
            ResultDto<GetProfitRatePercentageDefaultDto> result = await
                _CommonFacad.getProfitRatePercentageDefaultService.GetProfitRatePercentageDefault();
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("GetAllOffTypeService")]
        public async Task<ActionResult> GetAllOffTypeService()
        {
            ResultDto<List<ResultGetAllOffTypeDto>> result = await
                _CommonFacad.getAllOffTypeService.GetAllOffType();
            return new JsonResult(result);
        }

        [HttpPost]
        [Route("GetAllRolesCommon")]
        public async Task<ActionResult> GetAllRolesCommon()
        {
            ResultDto<List<ResultAllRolesCommonDto>> result = await
                _CommonFacad.getAllRolesCommonService.GetAllRoles();
            return new JsonResult(result);
        }
    }
}
