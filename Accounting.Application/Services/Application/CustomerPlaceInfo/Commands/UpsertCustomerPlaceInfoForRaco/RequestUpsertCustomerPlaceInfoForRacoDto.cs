using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpsertCustomerPlaceInfoForRaco;

public class RequestUpsertCustomerPlaceInfoForRacoDto
{
    public Guid CustomerPlaceInfoId { get; set; }

    public Guid CustomerId { get; set; }

    public string Name { get; set; }

    [Required]
    public string Address { get; set; }

    public decimal Lng { get; set; }

    public decimal Lat { get; set; }

    public Guid GuildId { get; set; }

    public Guid ClassId { get; set; }

    public decimal Metrazh { get; set; }
}