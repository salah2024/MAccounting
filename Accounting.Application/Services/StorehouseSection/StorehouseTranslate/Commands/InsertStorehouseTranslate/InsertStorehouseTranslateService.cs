using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Commands.InsertStorehouseTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.StoreHouse;

namespace Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Commands.InsertStorehouseTranslate;

public class InsertStorehouseTranslateService: IInsertStorehouseTranslateService
{
    private IDataBaseContext _context;

    public InsertStorehouseTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultInsertStorehouseTranslateDto> InsertStorehouseTranslate(NewStorehouseTranslateFrm reqfrm)
    {
        clsStorehouseTranslate storehouseTranslate = new clsStorehouseTranslate()
        {
            StorehouseId = reqfrm.StorehouseId,
            LanguageId = reqfrm.LanguageId,
            Name = reqfrm.Name,
            Description = reqfrm.Description
        };
        _context.StorehouseTranslates.Add(storehouseTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertStorehouseTranslateDto>()
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertStorehouseTranslateDto()
            {
                StorehouseTranslateId = storehouseTranslate.ID
            }
        };
    }
}