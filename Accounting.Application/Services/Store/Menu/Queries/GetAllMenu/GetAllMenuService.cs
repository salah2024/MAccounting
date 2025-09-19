using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Menu.Queries.GetAllMenu;
using Accounting.Common.Dto;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.Store.Menu.Queries.GetAllMenu;

public class GetAllMenuService: IGetAllMenuService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllMenuService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private List<PropertySubPropertyNameDto> GetAllPropertySubProperties(List<MenuPropertySubPropertiesDto> lstMenuPropertySubProperties)
    {
        List<PropertySubPropertyNameDto> lstPSFM = new List<PropertySubPropertyNameDto>();
        foreach (var item in lstMenuPropertySubProperties)
        {
            if (!lstPSFM.Any(x => x.PropertyId == item.PropertyId))
            {
                PropertySubPropertyNameDto PSP
                    = new PropertySubPropertyNameDto()
                    {
                        PropertyId = item.PropertyId,
                        PropertyName = item.PropertyName,
                        lstSubAttributes = new List<string>()
                        {
                            item.SubPropertyName
                        }
                    };
                lstPSFM.Add(PSP);
            }
            else
            {
                PropertySubPropertyNameDto PSP =
                    lstPSFM.Where(x => x.PropertyId == item.PropertyId).FirstOrDefault();
                PSP.lstSubAttributes.Add(item.SubPropertyName);
            }
        }
        return lstPSFM;
    }

    public ResultDto<List<ResultGetAllMenuDto>> GetAllMenu(string LangName)
    {
        Guid LanguageId = _context.BaseInfos.Where(x => x.Name.ToLower() == LangName.ToLower()).FirstOrDefault().ID;
        List<ResultGetAllMenuDto> Menu = _context.Menus
            //.Include(x => x.BaseInfoType)
            .Select(p => new ResultGetAllMenuDto()
            {
                Id = p.ID,
                Name = p.MenuTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    p.MenuTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : p.MenuName,
                Order = p.Order,
                ParentId = p.ParentId,
                RelatedTo = p.RelatedTo,
                TypeName = p.BaseInfoType.Name,
                UseForHeader = p.UseForHeader,
                lstMenuPropertySubProperties = p.MenuPropertySubProperties
                    .Select(item => new MenuPropertySubPropertiesDto
                    {
                        PropertyId = item.PropertySubProperty.PropertyId,
                        PropertyName = item.PropertySubProperty.Property.Name,
                        SubPropertyName = item.PropertySubProperty.SubProperty.Name,
                    }).ToList(),
            }).OrderBy(x => x.Order).AsEnumerable().ToList();
        foreach (var item in Menu)
        {
            item.lstPropertySubPropertyName = GetAllPropertySubProperties(item.lstMenuPropertySubProperties);
        }
        //.Select(p => new ResultGetAllMenuDto
        //{
        //    Id = p.Id,
        //    Name = p.Name,
        //    Order = p.Order,
        //    ParentId = p.ParentId,
        //    RelatedTo = p.RelatedTo,
        //    TypeName = p.TypeName,
        //    UseForHeader = p.UseForHeader,
        //    lstPropertySubPropertyName = GetAllPropertySubProperties(p.lstMenuPropertySubProperties),
        //}).ToList();
        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllMenuDto>>()
        {
            Data = Menu,
            IsSuccess = true,
            Message = strMessage,
            ListCount = Menu.Count
        };
    }
}