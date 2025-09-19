namespace Accounting.Application.Services.Application.Customer.Commands.UpSert;

/// <summary>
/// خروجی "ایجاد و ویرایش" مشتری
/// </summary>
public class ResultUpsertCustomerDto
{
    /// <summary>
    /// آیدی مشتری
    /// </summary>
    public Guid CustomerId { get; set; }
}