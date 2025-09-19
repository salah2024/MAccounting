using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.UserSection.User.Queries.SearchOnUsers;

/// <summary>
/// درخواست جستجو روی کاربران
/// </summary>
public class RequestSearchOnUsersDto
{
    [MaxLength(100)]
    public string Query { get; set; } = null!;

    public int Page { get; set; }
}