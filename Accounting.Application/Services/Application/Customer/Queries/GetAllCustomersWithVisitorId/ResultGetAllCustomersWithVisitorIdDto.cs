using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.UserManager;

namespace Accounting.Application.Services.Application.Customer.Queries.GetAllCustomersWithVisitorId;

public class ResultGetAllCustomersWithVisitorIdDto
{
    public Guid CustomerId { get; set; }
    public Guid LanguageId { get; set; }
    public Guid NationalityId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public bool Gender { get; set; }
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? BirthDate { get; set; }
    public Guid? CreatorId { get; set; }
    public string? NationalCode { get; set; }
    public DateTime? UpdateTime { get; set; }
    public DateTime? InsertDate { get; set; }
    public int PlaceInfoCount { get; set; }
    public bool IsConfirm { get; set; }

    /// <summary>
    /// اختلاف بین بدهکاری و بستانکاری
    /// </summary>
    public decimal CreditBalance { get; set; }

    /// <summary>
    /// وضعیت کلی حساب
    /// بدهکار یا بستانکار یا بالانس
    /// </summary>
    public BalanceStatus BalanceStatus { get; set; }
}