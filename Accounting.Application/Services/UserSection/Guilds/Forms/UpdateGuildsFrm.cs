using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.Guilds.Forms;

public class UpdateGuildsFrm
{
    public Guid GuildsId { get; set; }
    [Required]
    [Display(Name = "Title")]
    [MaxLength(50)]
    public string Name { get; set; }
    [Display(Name = "Description")]
    [MaxLength(200)]
    public string? Description { get; set; }
}