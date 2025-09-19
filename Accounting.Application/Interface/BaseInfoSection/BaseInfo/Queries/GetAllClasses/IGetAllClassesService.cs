namespace Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllClasses;

public interface IGetAllClassesService
{
    Task<Dictionary<Guid, string>> ExecuteAsync(Guid languageId);
}
