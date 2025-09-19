using Accounting.Application.Interface.RouteSection.ProvinceCityTranslate.Commands.DeleteProvinceCityTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Commands.DeleteProvinceCityTranslate;

public class DeleteProvinceCityTranslateService: IDeleteProvinceCityTranslateService
{
    private IDataBaseContext _context;

    public DeleteProvinceCityTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteProvinceCityTranslate(RequestDeleteProvinceCityTranslateDto reqFrm)
    {
        var provinceCityTranslate = _context.ProvinceCityTranslates.FirstOrDefault(g => g.ID == reqFrm.Id);
        if (provinceCityTranslate != null)
        {
            provinceCityTranslate.IsDeleted = true;
            provinceCityTranslate.RemoveDateTime = DateTime.Now;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Delete was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "No record found"
            };
        }
    }
}