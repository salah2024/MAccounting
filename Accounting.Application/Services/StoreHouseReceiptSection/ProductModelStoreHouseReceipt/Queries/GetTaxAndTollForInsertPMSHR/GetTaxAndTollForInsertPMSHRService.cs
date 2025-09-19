using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetTaxAndTollForInsertPMSHR;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetTaxAndTollForInsertPMSHR;

public class GetTaxAndTollForInsertPMSHRService : IGetTaxAndTollForInsertPMSHRService
{
    private readonly IDataBaseContext _context;
    public GetTaxAndTollForInsertPMSHRService(IDataBaseContext context)
    {
            _context = context;
        }

    public ResultDto<ResultTaxAndTollForInsertPMSHR> GetTaxAndTollForInsertPMSHR()
    {
            List<QuestionSettingForTaxAndTollForInsertPMSHRDto> lstQuestionSetting = _context.QuestionSettings.Where(x => x.Abbreviation.ToLower() == "etax" ||
                                                               x.Abbreviation.ToLower() == "etoll").Select(QS => new QuestionSettingForTaxAndTollForInsertPMSHRDto
                                                               {
                                                                   Abbreviation = QS.Abbreviation,
                                                                   Question = QS.Question,
                                                                   Value = QS.Settings.FirstOrDefault().AnswerValue
                                                               }).ToList();
            Guid AnswerTypeId = _context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer)
                .SingleOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper()).Answer.ID;

            ResultTaxAndTollForInsertPMSHR TAT = new ResultTaxAndTollForInsertPMSHR();
            foreach (var QS in lstQuestionSetting)
            {
                if (QS.Abbreviation.ToLower() == "etax")
                {
                    TAT.Tax = QS.Value == null ? "0" : QS.Value.Value.ToString("n2");
                }
                else if (QS.Abbreviation.ToLower() == "etoll")
                {
                    TAT.Toll = QS.Value == null ? "0" : QS.Value.Value.ToString("n2");
                }
                TAT.TypeId = AnswerTypeId;
            }

            return new ResultDto<ResultTaxAndTollForInsertPMSHR>()
            {
                Data = TAT,
                IsSuccess = false,
                Message = "return data successful",
            };
        }
}