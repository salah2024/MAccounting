using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Commands.DeleteStorehouseArrangementWithStorehouseId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Cammands.DeleteStorehouseArrangementWithParentId;



public class DeleteStorehouseArrangementWithStorehouseIdService: IDeleteStorehouseArrangementWithStorehouseIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public DeleteStorehouseArrangementWithStorehouseIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private bool CheckIsUsedArrangement(Guid Id)
    {
        return _context.ProductModelStorehouses.Any(x => x.StorehouseId == Id);
    }

    private List<bool> SetAllStorehouseArrangementToDelete(Guid StorehouseArrangementId, List<bool> lstBlnCheck)
    {
        bool blnCheck = false;
        var result = _context.Storehouses.Where(a => a.ParentId == StorehouseArrangementId).ToList();
        if (result != null)
        {
            foreach (var item in result)
            {
                blnCheck = CheckIsUsedArrangement(item.ID);
                if (blnCheck)
                    lstBlnCheck.Add(blnCheck);
                item.IsDeleted = true;
                item.RemoveDateTime = DateTime.Now;
                SetAllStorehouseArrangementToDelete(item.ID, lstBlnCheck);
            }
        }
        return lstBlnCheck;
    }
    public ResultDto DeleteStorehouseArrangementWithStorehouseId(RequestDeleteStorehouseArrangementWithStorehouseIdDto request)
    {
        try
        {
            bool blnCheck = CheckIsUsedArrangement(request.StorehouseId);
            if (!blnCheck)
            {
                clsUserGroup UserGroup = _context.UserGroups.Where(x => x.ID == request.StorehouseId).FirstOrDefault();
                UserGroup.IsDeleted = true;
                UserGroup.RemoveDateTime = DateTime.Now;
                List<bool> lstBlnIsDeleted = SetAllStorehouseArrangementToDelete(request.StorehouseId, new List<bool>());
                bool blnIsDeleted = false;
                foreach (var item in lstBlnIsDeleted)
                {
                    if (item)
                    {
                        blnIsDeleted = true;
                        break;
                    }
                }
                if (!blnIsDeleted)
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
                        IsSuccess = false,
                        Message = strMessage
                    };
                }
            }
            else
            {
                string strMessage = "the Arrangement be Used In ProductModel";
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