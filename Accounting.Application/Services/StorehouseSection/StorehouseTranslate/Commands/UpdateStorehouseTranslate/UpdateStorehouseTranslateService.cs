using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Commands.UpdateStorehouseTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Commands.UpdateStorehouseTranslate;

public class UpdateStorehouseTranslateService: IUpdateStorehouseTranslateService
{
    private IDataBaseContext _context;

    public UpdateStorehouseTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto UpdateStorehouseTranslate(UpdateStorehouseTranslateFrm reqFrm)
    {
        var result = _context.StorehouseTranslates.FirstOrDefault(s => s.ID == reqFrm.StorehouseTranslateId);
        if (result != null)
        {
            result.LanguageId = reqFrm.LanguageId;
            result.Name = reqFrm.Name;
            result.Description = reqFrm.Description;
            result.UpdateDateTime = DateTime.Now;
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