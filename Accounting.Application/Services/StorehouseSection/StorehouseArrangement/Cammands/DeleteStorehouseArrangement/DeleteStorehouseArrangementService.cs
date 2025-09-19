using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Commands.DeleteStorehouseArrangement;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Cammands.DeleteStorehouseArrangement;

public class DeleteStorehouseArrangementService: IDeleteStorehouseArrangementService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public DeleteStorehouseArrangementService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private bool CheckIsUsedArrangement(Guid Id)
    {
        return _context.ProductModelStorehouses.Any(x => x.StorehouseId == Id);
    }

    private bool SetAllStorehouseArrangementToDelete(Guid StorehouseArrangementId, bool blnCheck)
    {
        var result = _context.Storehouses.Where(a => a.ParentId == StorehouseArrangementId).ToList();
        if (result != null)
        {
            foreach (var item in result)
            {
                blnCheck = CheckIsUsedArrangement(item.ID);
                if (blnCheck)
                    return true;
                item.IsDeleted = true;
                item.RemoveDateTime = DateTime.Now;
                SetAllStorehouseArrangementToDelete(item.ID, blnCheck);
            }
        }
        return blnCheck;
    }

    public ResultDto DeleteStorehouseArrangement(RequestDeleteStorehouseArrangementDto request)
    {
        try
        {
            var result = _context.Storehouses.FirstOrDefault(a => a.ID == request.StorehouseArrangementId);
            if (result != null)
            {
                result.IsDeleted = true;
                result.RemoveDateTime = DateTime.Now;
                bool blnCheck = SetAllStorehouseArrangementToDelete(request.StorehouseArrangementId, false);
                if (!blnCheck)
                {
                    _context.SaveChanges();
                    string strMessage = "Delete was successful";
                    return new ResultDto()
                    {
                        IsSuccess = true,
                        Message = strMessage
                    };
                }
                else
                {
                    string strMessage = "the Arrangement be Used In ProductModel";
                    return new ResultDto()
                    {
                        IsSuccess = true,
                        Message = strMessage
                    };
                }
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = strMessage
                };
            }
        }
        catch
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while deleting";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = strMessage,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}