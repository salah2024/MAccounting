using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;

public class CustomerInsertIraqFrm
{
    public Guid LanguageId { get; set; }

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = null!;

    [Required]
    [MaxLength(10)]
    public string Mobile { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    [EmailAddress]
    public string Email { get; set; } = null!;
}