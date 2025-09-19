using Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceWithCustomerPlaceId;
using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfoClass;
using Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuilds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Dtos;

public class DataForCreateCustomerPlaceDto
{
    // نام صاحب مغازه
    public string FullName { get; set; }
    /// <summary>
    /// لیست تمامی کشور ها
    /// </summary>
    public Dictionary<Guid, string> Countries { get; set; }
    /// <summary>
    /// لیست تمام صنف ها 
    /// </summary>
    public List<ResultGetAllGuildsDto> GuildsList { get; set; }
    /// <summary>
    /// لیست تمام کلاس ها 
    /// </summary>
    public List<ResultGetAllCustomerPlaceInfoClassDto> ClassesList { get; set; }

    /// <summary>
    /// اطلاعات محل کار
    /// </summary>
    public EditData EditData { get; set; }
}

public class EditData
{
    public ResultGetCustomerPlaceWithCustomerPlaceIdDto CustomerPlace { get; set; }
    public Dictionary<Guid, string> Provinces { get; set; }
    public Dictionary<Guid, string> Cities { get; set; }
    public Dictionary<Guid, string> Areas { get; set; }
    public Dictionary<Guid, string> Routes { get; set; }
}