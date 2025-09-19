using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.Language.Queries.GetlanguageWithId;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.LanguageSection.Language.Queries.GetLanguageWithId;

public class GetLanguageWithLanguageIdService: IGetLanguageWithLanguageIdService
{
    private readonly IDataBaseContext _context;
    public GetLanguageWithLanguageIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetLanguageWithIdDto> GetLanguageWithLanguageId(RequestGetLanguageWithIdDto request)
    {
        try
        {
            ResultGetLanguageWithIdDto ResultGetLanguageDto =
                _context.BaseInfos.Include(x=>x.BaseInfoType).Where(x=>x.BaseInfoType.Name.ToLower()=="language" 
                                                                       && x.ID==request.LanguageId)
                    .Select(p => new ResultGetLanguageWithIdDto
                    {
                        Description = p.Description,
                        LanguageName = p.Name,
                        LanguageId = p.ID,
                    }).FirstOrDefault();
            if (ResultGetLanguageDto!=null)
            {
                return new ResultDto<ResultGetLanguageWithIdDto>()
                {
                    IsSuccess = true,
                    Message = "The record found",
                    Data = ResultGetLanguageDto,
                };
            }
            else
            {
                return new ResultDto<ResultGetLanguageWithIdDto>()
                {
                    IsSuccess = false,
                    Message = "The record was not found",
                    Data = new ResultGetLanguageWithIdDto(),
                };
            }
               
        }
        catch (Exception ex)
        {
            return new ResultDto<ResultGetLanguageWithIdDto>()
            {
                IsSuccess = false,
                Message = "Error in system",
                Data = new ResultGetLanguageWithIdDto(),
            };
        }
    }

}