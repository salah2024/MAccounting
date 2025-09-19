using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.SellFactor;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Store.UserOrderAddress;

[Table("tblUserOrderAddress",Schema = "dbo")]
public class clsUserOrderAddress:clsBaseEntity
{
    [ForeignKey("SellFactor")]
    public Guid SellFactorId { get; set; }
    public clsSellFactor SellFactor { get; set; }   
    public string PostalCode { get; set; }
    public string PhoneNumber { get; set; }
    public string Address { get; set; }
}