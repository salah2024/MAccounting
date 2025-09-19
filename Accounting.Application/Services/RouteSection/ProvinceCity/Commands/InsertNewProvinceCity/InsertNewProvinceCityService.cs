using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.ProvinceCity.Commands.InsertProvinceCity;
using Accounting.Application.Services.RouteSection.ProvinceCity.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.RouteManagement;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.RouteSection.ProvinceCity.Commands.InsertNewProvinceCity;

public class InsertNewProvinceCityService : IInsertNewProvinceCityService
{
    private readonly IDataBaseContext _context;

    public InsertNewProvinceCityService(
        IDataBaseContext context)
    {
        _context = context;
    }

    public async Task<ResultDto<ResultInsertNewProvinceCityDto>> ExecuteAsync(NewProvinceCityFrm reqFrm)
    {
        var countryProvinceCityToAdd = new clsProvinceCity
        {
            ParentId = reqFrm.ParentId,
            Name = reqFrm.Name,
            Des = reqFrm.Des,
            Priority = GetPriority(reqFrm.ParentId)
        };
        _context.ProvinceCities.Add(countryProvinceCityToAdd);
        await _context.SaveChangesAsync();

        return new ResultDto<ResultInsertNewProvinceCityDto>
        {
            Data = new ResultInsertNewProvinceCityDto
            {
                ProvinceCityId = countryProvinceCityToAdd.ID
            },
            IsSuccess = true,
            Message = ConstantKeys.InsertDoneSuccessfully
        };
    }

    private int GetPriority(Guid? parentId)
    {
        var lastCountryProvinceCityPriority = _context.ProvinceCities
            .Where(x => x.ParentId == parentId)
            .OrderBy(x => x.Priority).Select(x => x.Priority)
            .LastOrDefault();
        return lastCountryProvinceCityPriority + 1;
    }
}