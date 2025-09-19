namespace Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllUnitsInDictionary;

/// <summary>
/// گرفتن تمامی واحد ها در خروجی دیکشنری
/// </summary>
public interface IGetAllUnitsInDictionaryService
{
    Task<Dictionary<Guid, string>> ExecuteAsync();
}