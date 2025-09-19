using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductModelOffCommissionVisitor")]
public class clsProductModelOffCommissionVisitor:clsBaseEntity
{
    public Guid ProductModelOffCommissionId { get; set; }
    public Guid UserInfoId { get; set; }
}