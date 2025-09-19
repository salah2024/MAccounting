using System.Reflection;
using Accounting.Application.Interface.BankAndChequeSection.ChequePaper.Queries.GetAllChequePaperWithChequeBookId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Common.Pagination;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.BankAndChequeSection.ChequePaper.Queries.GetAllChequePaperWithChequeBookId;

public class GetAllChequePaperWithChequeBookIdService: IGetAllChequePaperWithChequeBookIdService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllChequePaperWithChequeBookIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllChequePaperWithChequeBookIdDto>> GetAllChequePaperWithChequeBookId(
        RequestGetAllChequePaperWithChequeBookIdDtto request)
    {
        try
        {
            int rowsCount = 0;
            var qryGetAllChequePaper = _context.ChequePapers.Where(c => c.ChequeBookId == request.ChequeBookId).Select(
                item => new ResultGetAllChequePaperWithChequeBookIdDto()
                {
                    ChequePaperId = item.ID,
                    SerialNumber =  item.SerialNumber,
                    ShenaseSayadi = item.ShenaseSayadi,
                    StatusName = item.Status.Name,
                    StatusId = item.Status.ID
                }).OrderBy(x=>x.SerialNumber).AsQueryable();
            string[] strParameter = request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = request.parameterAndSearchValue.SearchValue;
            List<ResultGetAllChequePaperWithChequeBookIdDto> lstAllChequePaper = new List<ResultGetAllChequePaperWithChequeBookIdDto>();
            if (qryGetAllChequePaper != null)
            {
                if (strParameter.Contains("All") || strParameter[0] == "")
                {
                    qryGetAllChequePaper = qryGetAllChequePaper.Where(c => c.SerialNumber.Contains(strSearchValue));
                    lstAllChequePaper = qryGetAllChequePaper.ToPaged(request.Page, request.PageSize, out rowsCount).OrderBy(x => x.SerialNumber)
                        .ToList();
                }
                else
                {
                    foreach (var item in strParameter)
                    {
                        switch (item.ToLower())
                        {
                            case "serial":
                            {
                                qryGetAllChequePaper =
                                    qryGetAllChequePaper.Where(c => c.SerialNumber.Contains(strSearchValue));
                                break;
                            }
                            case "status":
                            {
                                qryGetAllChequePaper =
                                    qryGetAllChequePaper.Where(c => c.StatusName.Contains(strSearchValue));
                                break;
                            }
                            case "shenasesayadi":
                            {
                                qryGetAllChequePaper =
                                    qryGetAllChequePaper.Where(c => c.SerialNumber.Contains(strSearchValue));
                                break;
                            }
                            default:
                                break;
                        }
                            
                    }
                    lstAllChequePaper = qryGetAllChequePaper.OrderBy(x => x.SerialNumber).ToPaged(request.Page, request.PageSize, out rowsCount).ToList();
                }
                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultGetAllChequePaperWithChequeBookIdDto>>()
                {
                    IsSuccess = true,
                    Message = strMessage,
                    Data = lstAllChequePaper
                };
            }
            else
            {
                string strMessage = "record not found";
                return new ResultDto<List<ResultGetAllChequePaperWithChequeBookIdDto>>()
                {
                    IsSuccess = false,
                    Message = strMessage,
                    Data = new List<ResultGetAllChequePaperWithChequeBookIdDto>()
                };
            }

        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while listing";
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
            return new ResultDto<List<ResultGetAllChequePaperWithChequeBookIdDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllChequePaperWithChequeBookIdDto>()
            };
        }
            
    }

}