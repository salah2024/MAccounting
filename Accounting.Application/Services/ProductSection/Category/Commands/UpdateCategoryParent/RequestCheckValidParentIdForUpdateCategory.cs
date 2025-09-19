namespace Accounting.Application.Services.ProductSection.Category.Commands.UpdateCategoryParent;

public class RequestCheckValidParentIdForUpdateCategory
{
    public Guid CategoryId { get; set; }
    public Guid? ParentId { get; set; }
}