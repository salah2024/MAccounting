using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Commands.DeleteStorehouseTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Commands.DeleteStorehouseTranslate;

public class DeleteStorehouseTranslateService: IDeleteStorehouseTranslateService
{
    private IDataBaseContext _context;

    public DeleteStorehouseTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteStorehouseTranslate(RequestDeleteStorehouseTranslateDto reqFrm)
    {
        var result = _context.StorehouseTranslates.FirstOrDefault(s => s.ID == reqFrm.Id);
        if (result != null)
        {
            result.IsDeleted = true;
            result.RemoveDateTime = DateTime.Now;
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