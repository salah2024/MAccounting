using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Supplier.SupplierCorrespondence.Forms;

public class UpdateSupplierCorrespondenceFrm
{
    public Guid Id { get; set; }
    public Guid SupplierInfoId { get; set; }
    public Guid? UserFromOtherCallNumberId {get;set;}
    public string? UserFullName { get; set; }
    public string Dialog { get; set; }
}
