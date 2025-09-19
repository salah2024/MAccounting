using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModel.Queries.GetGenerateMainBarCodeForProductModelInsert;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductModel.Queries.GetGenerateMainBarCodeForProductModelInsert;



public class GetGenerateMainBarCodeForProductModelInsertService: IGetGenerateMainBarCodeForProductModelInsertService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;
    public GetGenerateMainBarCodeForProductModelInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetGenerateMainBarCodeForProductInsertDto> GetGenerateMainBarCodeForProductModelInsert(RequestGetGenerateMainBarCodeForProductInsertDto request)
    {
        try
        {
            string getProductCode = "";
            getProductCode = _context.Products.Where(c => c.ID == request.ProductId).FirstOrDefault().Code;

            var getLastMainBarCode1 = _context.ProductModels.Where(c => c.ProductId == request.ProductId).Select(item => new ProductModelDto
            {
                MainBarcode = item.MainBarcode,
                dMainBarcode = decimal.Parse(item.MainBarcode),
            }).ToList();

            var getLastMainBarCode = getLastMainBarCode1.OrderByDescending(cc => cc.dMainBarcode).FirstOrDefault();
            if (getLastMainBarCode == null)
            {
                return new ResultDto<ResultGetGenerateMainBarCodeForProductInsertDto>()
                {
                    IsSuccess = true,
                    Message = "the code was return correctly",
                    Data = new ResultGetGenerateMainBarCodeForProductInsertDto()
                    {
                        MainBarCode = (getProductCode != "0" ? getProductCode + "01" : "01")
                    }
                };
            }
            else
            {
                if (getLastMainBarCode.MainBarcode == getProductCode)
                {
                    return new ResultDto<ResultGetGenerateMainBarCodeForProductInsertDto>()
                    {
                        IsSuccess = true,
                        Message = "the code was return correctly",
                        Data = new ResultGetGenerateMainBarCodeForProductInsertDto()
                        {
                            MainBarCode = (getProductCode != "0" ? getProductCode + "01" : "01")
                        }
                    };
                }
                else
                {
                    int intLengthCode = getLastMainBarCode.MainBarcode.Length - getProductCode.Length;
                    if (intLengthCode > 0)
                    {
                        string strZero = "";
                        for (int i = 0; i < intLengthCode; i++)
                        {
                            strZero += "0";
                        }
                        string strNewCode = (long.Parse(getLastMainBarCode.MainBarcode.Substring(getLastMainBarCode.MainBarcode.Length - intLengthCode, intLengthCode)) + 1).ToString(strZero);
                        return new ResultDto<ResultGetGenerateMainBarCodeForProductInsertDto>()
                        {
                            IsSuccess = true,
                            Message = "the code was return correctly",
                            Data = new ResultGetGenerateMainBarCodeForProductInsertDto()
                            {
                                MainBarCode = (getProductCode != "0" ? getProductCode + strNewCode : strNewCode)
                            }
                        };
                    }
                    else
                    {
                        return new ResultDto<ResultGetGenerateMainBarCodeForProductInsertDto>()
                        {
                            IsSuccess = false,
                            Message = "The MainBarcode format is messed up",//فرمت کد بهم ریخته است
                            Data = new ResultGetGenerateMainBarCodeForProductInsertDto()
                        };
                    }
                }
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "an error while returning code";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto<ResultGetGenerateMainBarCodeForProductInsertDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultGetGenerateMainBarCodeForProductInsertDto()
            };
        }
    }
}

public class ProductModelDto
{
    public decimal dMainBarcode { get; set; }
    public string MainBarcode { get; set; }
}