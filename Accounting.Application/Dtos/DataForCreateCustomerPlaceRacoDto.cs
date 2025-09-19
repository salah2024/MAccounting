using Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceRacoWithCustomerPlaceId;
using Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceWithCustomerPlaceId;

namespace Accounting.Application.Dtos;

public class DataForCreateCustomerPlaceRacoDto
{
    // نام صاحب مغازه
    public string FullName { get; set; } = null!;

    /// <summary>
    /// لیست تمام صنف ها 
    /// </summary>
    public Dictionary<Guid, string> Guilds { get; set; } = null!;

    /// <summary>
    /// لیست تمام کلاس ها 
    /// </summary>
    public Dictionary<Guid, string> Classes { get; set; } = null!;

    /// <summary>
    /// اطلاعات مغازه
    /// </summary>
    public ResultGetCustomerPlaceRacoWithCustomerPlaceIdDto CustomerPlace { get; set; } = null!;
}