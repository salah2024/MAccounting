using Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllClasses;
using Accounting.Application.Interface.OtherSection.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllClasses;

public class GetAllClassesService(IDataBaseContext context) : IGetAllClassesService
{
    public Task<Dictionary<Guid, string>> ExecuteAsync(Guid languageId)
    {
        return context.BaseInfos.Include(x => x.BaseInfoTranslates).Where(x => x.BaseInfoType.Name == "CustomerPlaceClass")
            .ToDictionaryAsync(x => x.ID, x => x.BaseInfoTranslates.Where(bt => bt.LanguageId == languageId)
                .Select(bt => bt.Name)
                .FirstOrDefault() ?? x.Name);
    }
}