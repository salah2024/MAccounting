using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Commands.UpdatePropertySubPropertyForPMSHR;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Domain.Entities.PropertySubProperty;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Commands.UpdatePropertySubPropertyForPMSHR;



public class UpdatePropertySubPropertyForPMSHRService : IUpdatePropertySubPropertyForPMSHRService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public UpdatePropertySubPropertyForPMSHRService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdatePropertySubPropertyForPMSHR(UpdatePropertySubPropertyForPMSHRFrm request, ResultGetTokenDto resultGetTokenDto)
    {
        Guid gCurrentUserId = Guid.Parse(resultGetTokenDto.UserId);
        var result = _context.ProductModelStoreHouseReceiptPropertySubProperties.FirstOrDefault(p => p.ID == request.PropertySubPropertyForPMSHRId);
        if (result != null)
        {
            clsPropertySubProperty PropertySubProperty = _context.PropertySubProperties.Where(x => x.PropertyId == request.PropertyId
                && x.SubPropertyId == request.SubPropertyId).FirstOrDefault();

            result.PropertySubPropertyId = PropertySubProperty.ID;
            result.UpdateDateTime = DateTime.Now;
            result.UpdaterId = gCurrentUserId;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Update was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "The record was not found"
            };
        }
    }
}