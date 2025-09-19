using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Commands.UpdateProvinceCityTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Commands.UpdateProvinceCityTranslate;

public class UpdateProvinceCityTranslateService: IUpdateProvinceCityTranslateService
{
    private IDataBaseContext _context;

    public UpdateProvinceCityTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto UpdateProvinceCityTranslate(UpdateProvinceCityTranslateFrm reqFrm)
    {
        var result = _context.ProvinceCityTranslates.FirstOrDefault(t => t.ID == reqFrm.ProvinceCityTranslateId);
        if (result != null)
        {
            result.Name = reqFrm.Name;
            result.Description = reqFrm.Description;
            result.UpdateDateTime = DateTime.Now;
            result.LanguageId = reqFrm.LanguageId;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Update was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "The record was not found"
            };
        }
    }
}