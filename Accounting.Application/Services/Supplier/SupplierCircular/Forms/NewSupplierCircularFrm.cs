using Accounting.Domain.Entities.Supplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Supplier.SupplierCircular.Forms;

public class NewSupplierCircularFrm
{
    public Guid SupplierInfoId { get; set; }
    public string? Topic { get; set; }
    public string? Description { get; set; }
}
