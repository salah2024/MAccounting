using Accounting.Application.Interface.RouteSection.AreaTranslate.Commands.InsertAreaTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.RouteSection.AreaTranslate.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.RouteManagement;

namespace Accounting.Application.Services.RouteSection.AreaTranslate.Commands.InsertAreaTranslate;

public class InsertAreaTranslateService: IInsertAreaTranslateService
{
    private IDataBaseContext _context;

    public InsertAreaTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultInsertAreaTranslateDto> InsertAreaTranslate(NewAreaTranslateFrm reqFrm)
    {
        clsAreaTranslate areaTranslate = new clsAreaTranslate()
        {
            AreaId = reqFrm.AreaId,
            Name = reqFrm.Name,
            Description = reqFrm.Description,
            LanguageId = reqFrm.LanguageId
        };
        _context.AreaTranslates.Add(areaTranslate);
        _context.SaveChanges();
        return new ResultDto<ResultInsertAreaTranslateDto>()
        {
            IsSuccess = true,
            Message = "insert was done correctly",
            Data = new ResultInsertAreaTranslateDto()
            {
                AreaTranslateId = areaTranslate.ID
            }
        };
    }
}