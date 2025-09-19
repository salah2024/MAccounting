using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Queries.GetAllProductModelTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.ProductSection.ProductModelTranslate.Queries.GetAllProductModelTranslate;

public class GetAllProductModelTranslateService : IGetAllProductModelTranslateService
{
    private IDataBaseContext _context;

    public GetAllProductModelTranslateService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultGetAllProductModelTranslateDto>> GetAllProductModelTranslate(RequestGetAllProductModelTranslateDto Request)
    {
        List<ResultGetAllProductModelTranslateDto> lstPMT =
            _context.ProductModelTranslates.Where(x => x.ProductModelId == Request.ProductModelId)
                .Select(PMT => new ResultGetAllProductModelTranslateDto
                {
                    Id = PMT.ID,
                    Description = PMT.Description,
                    KeyWord = PMT.KeyWord,
                    Name = PMT.Name,
                    LanguageName=PMT.Language.Name
                }).ToList();

        return new ResultDto<List<ResultGetAllProductModelTranslateDto>>
        {
            IsSuccess = true,
            Data = lstPMT,
            ListCount = lstPMT.Count,
            Message = "The list was returned correctly"
        };
    }
}

public class ResultGetAllProductModelTranslateDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string KeyWord { get; set; }
    public string LanguageName { get; set; }
}

public class RequestGetAllProductModelTranslateDto
{
    public Guid ProductModelId { get; set; }
}