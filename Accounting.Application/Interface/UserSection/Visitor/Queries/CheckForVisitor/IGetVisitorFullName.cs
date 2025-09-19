using Accounting.Application.Services.UserSection.Visitor.Queries.CheckForVisitor;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.CheckForVisitor;

public interface IGetVisitorFullName
{
    /// <summary>
    /// گرفتن نام ویزیتور
    /// </summary>
    /// <returns></returns>
    Task<string?> ExecuteAsync(Guid visitorId);
}