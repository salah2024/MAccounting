namespace Accounting.Application.Services.Application.Customer.Commands.UpsertRaco;

/// <summary>
/// خروجی "ایجاد و ویرایش" مشتری
/// </summary>
public class ResultUpsertCustomerRacoDto
{
    /// <summary>
    /// آیدی مشتری
    /// </summary>
    public Guid CustomerId { get; set; }
}