using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Menu.Queries.GetAllMenuPanel;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.Pagination;

namespace Accounting.Application.Services.Store.Menu.Queries.GetAllMenuPanel;

public class GetAllMenuPanelService: IGetAllMenuPanelService
{
    private readonly IDataBaseContext _context;
    public GetAllMenuPanelService(IDataBaseContext context)
    {
        _context = context;
    }

    private List<MenuPanelPropertySubPropertyNameDto> GetAllPropertySubProperties(List<MenuPanelPropertySubPropertiesDto> lstMenuPanelPropertySubProperties)
    {
        List<MenuPanelPropertySubPropertyNameDto> lstPSFM = new List<MenuPanelPropertySubPropertyNameDto>();
        foreach (var item in lstMenuPanelPropertySubProperties)
        {
            if (!lstPSFM.Any(x => x.PropertyId == item.PropertyId))
            {
                MenuPanelPropertySubPropertyNameDto PSP
                    = new MenuPanelPropertySubPropertyNameDto()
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
                MenuPanelPropertySubPropertyNameDto PSP =
                    lstPSFM.Where(x => x.PropertyId == item.PropertyId).FirstOrDefault();
                PSP.lstSubAttributes.Add(item.SubPropertyName);
            }
        }
        return lstPSFM;
    }

    public ResultDto<List<ResultGetAllMenuPanelDto>> GetAllMenu(RequestGetAllMenuPanelDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
        int rowsCount = 0;
        var qryMenu = _context.Menus
            .Select(p => new ResultGetAllMenuPanelDto()
            {
                Id = p.ID,
                Name = p.MenuTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                    p.MenuTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault().Name : p.MenuName,
                Order = p.Order,
                ParentId = p.ParentId,
                RelatedTo = p.RelatedTo,
                TypeName = p.BaseInfoType.Name,
                UseForHeader = p.UseForHeader,
                lstMenuPropertySubProperties = p.MenuPropertySubProperties
                    .Select(item => new MenuPanelPropertySubPropertiesDto
                    {
                        PropertyId = item.PropertySubProperty.PropertyId,
                        PropertyName = item.PropertySubProperty.Property.Name,
                        SubPropertyName = item.PropertySubProperty.SubProperty.Name,
                    }).ToList(),
            }).OrderBy(x => x.Order).AsEnumerable();

        List<ResultGetAllMenuPanelDto> lstAllMenus = new List<ResultGetAllMenuPanelDto>();
        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        if (qryMenu != null)
        {
            if (strParameter.Contains("All") || strParameter.Length - 1 == 0)
            {
                qryMenu = qryMenu.Where(x => x.Name.Contains(strSearchValue));
                lstAllMenus = qryMenu.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "name":
                        {
                            qryMenu = qryMenu.Where(x => x.Name.Contains(strSearchValue));
                            break;
                        }
                        default:
                            break;
                    }
                }
                lstAllMenus = qryMenu.ToList();
            }
        }
            

        foreach (var item in lstAllMenus)
        {
            item.lstPropertySubPropertyName = GetAllPropertySubProperties(item.lstMenuPropertySubProperties);
        }

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllMenuPanelDto>>()
        {
            Data = lstAllMenus,
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}

public class RequestGetAllMenuPanelDto
{
    public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
public class ResultGetAllMenuPanelDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string RelatedTo { get; set; }
    public string TypeName { get; set; }
    public Guid? ParentId { get; set; }
    public int Order { get; set; }
    public bool UseForHeader { get; set; }
    public List<MenuPanelPropertySubPropertiesDto> lstMenuPropertySubProperties { get; set; }
    public List<MenuPanelPropertySubPropertyNameDto> lstPropertySubPropertyName { get; set; }
}

public class MenuPanelPropertySubPropertiesDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public string SubPropertyName { get; set; }
}

public class MenuPanelPropertySubPropertyNameDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public List<string> lstSubAttributes { get; set; }
}