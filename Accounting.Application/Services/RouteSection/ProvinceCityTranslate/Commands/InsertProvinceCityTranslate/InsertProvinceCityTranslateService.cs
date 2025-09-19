using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Commands.InsertProvinceCityTranslate;
using Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.RouteManagement;

namespace Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Commands.InsertProvinceCityTranslate;

public class InsertProvinceCityTranslateService: IInsertProvinceCityTranslateService
{
    private IDataBaseContext _context;

    public InsertProvinceCityTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultInsertProvinceCityTranslateDto> InsertProvinceCityTranslate(NewProvinceCityTranslateFrm reqFrm)
    {
        clsProvinceCityTranslate provinceCityTranslate = new clsProvinceCityTranslate()
        {
            ProvinceCityId = reqFrm.ProvinceCityId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            LanguageId = reqFrm.LanguageId
        };
        _context.ProvinceCityTranslates.Add(provinceCityTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertProvinceCityTranslateDto>()
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertProvinceCityTranslateDto()
            {
                ProvinceCityTranslateId = provinceCityTranslate.ID
            }
        };
    }
}