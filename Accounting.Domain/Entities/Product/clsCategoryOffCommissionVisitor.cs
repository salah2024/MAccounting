using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblCategoryOffCommissionVisitor")]
public class clsCategoryOffCommissionVisitor:clsBaseEntity
{
    public Guid CategoryOffCommissionId { get; set; }
    public Guid UserInfoId { get; set; }
}