using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Property.Commands.InsertNewProperty;
using Accounting.Application.Services.ProductSection.Property.Forms.InsertNewProperty;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.PropertySubProperty;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Property.Commands.InsertNewProperty;

public class InsertNewPropertyService: IInsertNewPropertyService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public InsertNewPropertyService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultInsertNewPropertyDto> InsertNewProperty(NewPropertyFrm reqFrm)
    {
        try
        {
            Guid gPropertyId = Guid.NewGuid();
            clsProperty Property = new clsProperty()
            {
                ID=gPropertyId,
                Name = reqFrm.Name,
                Description = reqFrm.Description,
            };
            _context.Properties.Add(Property);
            foreach (var item in reqFrm.lstSubProperties)
            {
                if (item.SubPropertyId!=null)
                {
                    clsPropertySubProperty PropertySubProperty = new clsPropertySubProperty()
                    {
                        PropertyId = gPropertyId,
                        SubPropertyId = item.SubPropertyId,
                    };
                    _context.PropertySubProperties.Add(PropertySubProperty);
                }
                else
                {
                    clsSubProperty subProperty=_context.SubProperties.Where(x=>x.Name==item.SubPropertyName).FirstOrDefault();
                    if (subProperty != null)
                    {
                        clsPropertySubProperty PropertySubProperty = new clsPropertySubProperty()
                        {
                            PropertyId = gPropertyId,
                            SubPropertyId = subProperty.ID,
                        };
                        _context.PropertySubProperties.Add(PropertySubProperty);
                    }
                    else
                    {
                        Guid gSubPropertyId = Guid.NewGuid();
                        clsSubProperty subPropertyInsert = new clsSubProperty
                        {
                            ID = gSubPropertyId,
                            Name = item.SubPropertyName,
                            Description=item.SubPropertyDescription,
                        };
                        _context.SubProperties.Add(subPropertyInsert);

                        clsPropertySubProperty PropertySubProperty = new clsPropertySubProperty()
                        {
                            PropertyId = gPropertyId,
                            SubPropertyId = gSubPropertyId,
                        };
                        _context.PropertySubProperties.Add(PropertySubProperty);
                    }
                }
            }
            _context.SaveChanges();

            return new ResultDto<ResultInsertNewPropertyDto>()
            {
                IsSuccess = true,
                Message = "insert was Success",
                Data = new ResultInsertNewPropertyDto()
                {
                    PropertyId = Property.ID
                }
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while inserting";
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
            return new ResultDto<ResultInsertNewPropertyDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultInsertNewPropertyDto()
            };
        }
    }
}