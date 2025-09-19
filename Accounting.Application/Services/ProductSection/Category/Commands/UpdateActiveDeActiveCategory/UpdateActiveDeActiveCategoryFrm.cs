namespace Accounting.Application.Services.ProductSection.Category.Commands.UpdateActiveDeActiveCategory;

public class UpdateActiveDeActiveCategoryFrm
{
    public Guid CategoryId { get; set; }
    public bool IsActive { get; set; }
}