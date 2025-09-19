using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.ProductSection.Product.Forms;

public class NewProductFrm
{
        
    public Guid CategoryId { get; set; }
    public Guid? BrandId { get; set; }
    public string Name { get; set; }
    public string NickName { get; set; }
    public string Description { get; set; }

    [Required]
    [RegularExpression("[0-9]+", ErrorMessage = "The entered code is invalid")]
    public string Code { get; set; }
}