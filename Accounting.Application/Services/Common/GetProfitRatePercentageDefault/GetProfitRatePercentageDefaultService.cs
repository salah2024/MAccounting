using Accounting.Application.Interface.Common.GetProfitRatePercentageDefault;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Setting;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Common.GetProfitRatePercentageDefault;

public class GetProfitRatePercentageDefaultService(IDataBaseContext context) : IGetProfitRatePercentageDefaultService
{
    private IDataBaseContext _context = context;
    public async Task<ResultDto<GetProfitRatePercentageDefaultDto>> GetProfitRatePercentageDefault()
    {
        decimal dProfitRatePercentage = 0;

        //Profit rate percentage of the purchased product
        //درصد نرخ سود محصول خریداری شده
        clsSetting blnAnswer = await _context.Settings.Include(x => x.QuestionSetting).FirstAsync(x => x.QuestionSetting.Abbreviation.ToUpper() == "PRPOPP");

        if (blnAnswer != null)
            dProfitRatePercentage = blnAnswer.AnswerValue != null ? blnAnswer.AnswerValue.Value : 0;

        return new ResultDto<GetProfitRatePercentageDefaultDto>
        {
            IsSuccess = true,
            Data = new GetProfitRatePercentageDefaultDto
            {
                ProfitRatePercentage = dProfitRatePercentage
            }
        };
    }
}