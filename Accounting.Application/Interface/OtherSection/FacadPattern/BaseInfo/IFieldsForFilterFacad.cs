using Accounting.Application.Interface.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;

public interface IFieldsForFilterFacad
{
    IGetAllWithObjectNameService getAllWithObjectNameService { get; }
}