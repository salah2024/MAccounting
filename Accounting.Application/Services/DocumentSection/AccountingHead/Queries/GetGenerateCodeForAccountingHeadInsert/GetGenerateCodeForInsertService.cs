using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetGenerateCodeForAccountingHeadInsert;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using System.Globalization;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetGenerateCodeForAccountingHeadInsert;

public class GetGenerateCodeForAccountingHeadInsertService : IGetGenerateCodeForAccountingHeadInsertService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;
    public GetGenerateCodeForAccountingHeadInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetGenerateCodeForAccountingHeadDto> GetGenerateCodeForAccountingHeadInsert(RequestGetGenericCodeForAccountingHeadInsertDto request)
    {
        string getParentCode = "";
        getParentCode = _context.AccountingHeads.Where(c => c.ID == request.ParentId).FirstOrDefault().Code;

        var getLastCode1 = _context.AccountingHeads.Where(c => c.ParentId == request.ParentId).Select(item => new AccountingHeadsDto
        {
            Code = item.Code,
            dCode = decimal.Parse(item.Code, CultureInfo.InvariantCulture),
        }).ToList();

        var getLastCode = getLastCode1.OrderByDescending(cc => cc.dCode).FirstOrDefault();

        if (getLastCode == null)
        {
            return new ResultDto<ResultGetGenerateCodeForAccountingHeadDto>()
            {
                IsSuccess = true,
                Message = "the code was return correctly",
                Data = new ResultGetGenerateCodeForAccountingHeadDto()
                {
                    Code = (getParentCode != "0" ? getParentCode + "001" : "001")
                }
            };
        }
        else
        {
            string getLastCodeWithoutPoint = getLastCode.Code.Split('.').First();
            int intLengthCode = getLastCodeWithoutPoint.Length - getParentCode.Length;
            if (intLengthCode > 0)
            {
                string strZero = "";
                for (int i = 0; i < intLengthCode; i++)
                {
                    strZero += "0";
                }
                string strNewCode = ((long.Parse(getLastCodeWithoutPoint.Substring(getLastCodeWithoutPoint.Length - intLengthCode, intLengthCode)) + 1).ToString(strZero));
                return new ResultDto<ResultGetGenerateCodeForAccountingHeadDto>()
                {
                    IsSuccess = true,
                    Message = "the code was return correctly",
                    Data = new ResultGetGenerateCodeForAccountingHeadDto()
                    {
                        Code = (getParentCode != "0" ? getParentCode + strNewCode : strNewCode)
                    }
                };
            }
            else
            {
                return new ResultDto<ResultGetGenerateCodeForAccountingHeadDto>()
                {
                    IsSuccess = false,
                    Message = "The code format is messed up",//فرمت کد بهم ریخته است
                    Data = new ResultGetGenerateCodeForAccountingHeadDto()
                };
            }
        }
    }
}