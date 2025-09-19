using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Menu.Queries.GetMenuWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.Store.Menu.Queries.GetMenuWithId;

public class GetMenuWithIdService: IGetMenuWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetMenuWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    private List<PSPForMenuEditDto> GetAllPropertySubProperties(List<PropertySubPropertyForMenuEditDto> lstPropertySubPropertyForMenuEdits)
    {
        List<PSPForMenuEditDto> lstPSFM = new List<PSPForMenuEditDto>();
        foreach (var item in lstPropertySubPropertyForMenuEdits)
        {
            if (!lstPSFM.Any(x => x.PropertyId == item.PropertyId))
            {
                PSPForMenuEditDto PSP
                    = new PSPForMenuEditDto()
                    {
                        PropertyId = item.PropertyId,
                        lstSubPropertyIds = new List<Guid?>()
                        {
                            item.SubPropertyId,
                        }
                    };
                lstPSFM.Add(PSP);
            }
            else
            {
                PSPForMenuEditDto PSP =
                    lstPSFM.Where(x => x.PropertyId == item.PropertyId).FirstOrDefault();
                PSP.lstSubPropertyIds.Add(item.SubPropertyId);
            }
        }
        return lstPSFM;
    }
    public ResultDto<ResultMenuDto> GetMenuWithId(RequestMenuDto Request)
    {
        try
        {
            ResultMenuDto ResultMenu = _context.Menus.Where(x => x.ID == Request.MenuId)
                .Select(x => new ResultMenuDto()
                {
                    MenuName = x.MenuName,
                    RelatedTo = x.RelatedTo,
                    TypeId = x.TypeId,
                    TypeName=x.BaseInfoType.Name,
                    lstPSPForMenuEdit=x.MenuPropertySubProperties.Select(item =>new PropertySubPropertyForMenuEditDto
                    {
                        PropertyId = item.PropertySubProperty.PropertyId,
                        SubPropertyId = item.PropertySubProperty.SubPropertyId
                    }).ToList()
                }).AsEnumerable()
                .Select(x=> new ResultMenuDto
                {
                    MenuName=x.MenuName,
                    RelatedTo=x.RelatedTo,
                    TypeId=x.TypeId,
                    TypeName=x.TypeName,
                    lstPSPForMenuEdit=x.lstPSPForMenuEdit,
                    lstPSFM= GetAllPropertySubProperties(x.lstPSPForMenuEdit)

                }).FirstOrDefault();
            if (ResultMenu != null)
            {
                string strMessage = "The record found";
                return new ResultDto<ResultMenuDto>()
                {
                    Data = ResultMenu,
                    IsSuccess = true,
                    Message = strMessage,
                };
            }
            else
            {
                string strMessage = "The record was not found";

                return new ResultDto<ResultMenuDto>()
                {
                    Data = new ResultMenuDto(),
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while getting record info";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto<ResultMenuDto>()
            {
                Data = new ResultMenuDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}