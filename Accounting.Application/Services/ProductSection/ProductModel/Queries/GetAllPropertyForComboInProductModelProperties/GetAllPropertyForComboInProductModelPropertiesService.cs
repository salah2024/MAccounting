using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetAllPropertyForComboInProductModelProperties;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllPropertyForComboInProductModelProperties;
using Accounting.Common.Dto;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllPropertyForComboInProductProperties;

public class GetAllPropertyForComboInProductModelPropertiesService : IGetAllPropertyForComboInProductModelPropertiesService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllPropertyForComboInProductModelPropertiesService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllPropertyForComboInProductModelPropertiesDto>> GetAllPropertyForComboInProductModelProperties()
    {
        int rowsCount = 0;
        var qurGetAllProperty = _context.Properties.Select(x => new ResultGetAllPropertyForComboInProductModelPropertiesDto()
        {
            Id = x.ID,
            Name = x.Name,
            //Name = x.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
            //       x.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name,,
            Description = x.Description
        }).ToList();
        if (qurGetAllProperty.Count() > 0)
        {
            var result = qurGetAllProperty.ToList();
            return new ResultDto<List<ResultGetAllPropertyForComboInProductModelPropertiesDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = result,
                ListCount = rowsCount
            };
        }
        else
        {
            return new ResultDto<List<ResultGetAllPropertyForComboInProductModelPropertiesDto>>()
            {
                IsSuccess = true,
                Message = "The list is empty",
                Data = new List<ResultGetAllPropertyForComboInProductModelPropertiesDto>(),
                ListCount = rowsCount
            };
        }
    }
}