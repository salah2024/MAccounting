using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Property.Commands.UpdateProperty;
using Accounting.Application.Services.ProductSection.Property.Forms.UpdateProperty;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.PropertySubProperty;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Property.Commands.UpdateProperty;

public class UpdatePropertyService: IUpdatePropertyService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public UpdatePropertyService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto UpdateProperty(UpdatePropertyFrm reqFrm)
    {
        try
        {
            var result = _context.Properties.FirstOrDefault(c => c.ID == reqFrm.Id);
            if (result != null)
            {
                result.Name = reqFrm.Name;
                result.Description = reqFrm.Description;
                result.UpdateDateTime = DateTime.Now;

                List<PropertySubPropertiesDto> lstPropertySubProperties = new List<PropertySubPropertiesDto>();
                List<clsPropertySubProperty> lstCurrentPropertySubProperty = _context.PropertySubProperties.Include(x => x.SubProperty).Where(x => x.PropertyId == reqFrm.Id).ToList();
                foreach (var item in lstCurrentPropertySubProperty)
                {
                    bool IsUseInProductModelPropertySubProperty = _context.ProductModelPropertySubProperties.Any(x => x.PropertySubPropertyId == item.ID);
                    if (!IsUseInProductModelPropertySubProperty)
                    {
                        item.IsDeleted = true;
                        item.RemoveDateTime = DateTime.Now;
                    }
                    else
                    {
                        PropertySubPropertiesDto propertySubProperties = new PropertySubPropertiesDto
                        {
                            PropertyId = item.PropertyId,
                            SubPropertyId = item.SubPropertyId,
                            PropertySubPropertyName = item.Property.Name + " - " + item.SubProperty.Name
                        };
                        lstPropertySubProperties.Add(propertySubProperties);
                    }
                }

                List<string> lstPropertySubPropertyUsedName = new List<string>();
                foreach (var item in reqFrm.lstSubProperties)
                {
                    bool CheckIsAddPropertySubProperty = true;
                    if (item.SubPropertyId != null)
                    {
                        foreach (var ProSubPro in lstPropertySubProperties)
                        {
                            if (item.SubPropertyId == ProSubPro.SubPropertyId && reqFrm.Id == ProSubPro.PropertyId)
                            {
                                CheckIsAddPropertySubProperty = false;
                                lstPropertySubPropertyUsedName.Add(ProSubPro.PropertySubPropertyName);
                                break;
                            }
                        }

                        if (CheckIsAddPropertySubProperty)
                        {
                            clsPropertySubProperty PropertySubProperty = new clsPropertySubProperty()
                            {
                                PropertyId = reqFrm.Id,
                                SubPropertyId = item.SubPropertyId,
                            };
                            _context.PropertySubProperties.Add(PropertySubProperty);
                        }
                    }
                    else
                    {
                        clsSubProperty subProperty = _context.SubProperties.Where(x => x.Name == item.SubPropertyName).FirstOrDefault();
                        if (subProperty != null)
                        {
                            foreach (var ProSubPro in lstPropertySubProperties)
                            {
                                if (subProperty.ID == ProSubPro.SubPropertyId && reqFrm.Id == ProSubPro.PropertyId)
                                {
                                    CheckIsAddPropertySubProperty = false;
                                    lstPropertySubPropertyUsedName.Add(ProSubPro.PropertySubPropertyName);
                                    break;
                                }
                            }

                            if (CheckIsAddPropertySubProperty)
                            {
                                clsPropertySubProperty PropertySubProperty = new clsPropertySubProperty()
                                {
                                    PropertyId = reqFrm.Id,
                                    SubPropertyId = subProperty.ID,
                                };
                                _context.PropertySubProperties.Add(PropertySubProperty);
                            }
                        }
                        else
                        {
                            Guid gSubPropertyId = Guid.NewGuid();
                            clsSubProperty subPropertyInsert = new clsSubProperty
                            {
                                ID = gSubPropertyId,
                                Name = item.SubPropertyName,
                                Description = item.SubPropertyDescription,
                            };
                            _context.SubProperties.Add(subPropertyInsert);

                            clsPropertySubProperty PropertySubProperty = new clsPropertySubProperty()
                            {
                                PropertyId = reqFrm.Id,
                                SubPropertyId = gSubPropertyId,
                            };
                            _context.PropertySubProperties.Add(PropertySubProperty);
                        }
                    }
                }
                _context.SaveChanges();

                string str = "";
                foreach (var item in lstPropertySubPropertyUsedName)
                {
                    str += item+" ; ";
                }

                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = "Update was successful but The following items are used in ProductModel and cannot be changed " + str
                };
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "record was not found"
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while updating";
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
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}

public class PropertySubPropertiesDto
{
    public Guid PropertyId { get; set; }
    public Guid? SubPropertyId { get; set; }
    public string PropertySubPropertyName { get; set; }
}