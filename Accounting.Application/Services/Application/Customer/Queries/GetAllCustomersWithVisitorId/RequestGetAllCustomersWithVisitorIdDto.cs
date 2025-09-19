using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Application.Customer.Queries.GetAllCustomersWithVisitorId;

public class RequestGetAllCustomersWithVisitorIdDto
{
    //public ParameterForFilterSearchDto parameterAndSearchValue { get; set; }

    [MaxLength(100)]
    public string? ParameterSearch { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }

    /// <summary>
    /// فقط نمایش مشتری های ویزیتور جاری
    /// </summary>
    public bool ShowOnlyVisitorCustomer { get; set; }
}