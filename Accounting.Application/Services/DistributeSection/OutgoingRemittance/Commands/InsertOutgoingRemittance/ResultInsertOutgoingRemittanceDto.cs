namespace Accounting.Application.Services.DistributeSection.OutgoingRemittance.Commands.InsertOutgoingRemittance;

/// <summary>
/// خروجی ساخت حواله خروج
/// </summary>
public class ResultInsertOutgoingRemittanceDto
{
    /// <summary>
    /// آیدی حواله خروج
    /// </summary>
    public Guid OutgoingRemittanceId { get; set; }

    /// <summary>
    /// شماره حواله خروج
    /// </summary>
    public int OutgoingRemittanceNumber { get; set; }
}