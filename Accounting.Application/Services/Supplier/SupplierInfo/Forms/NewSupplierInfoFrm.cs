using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Supplier.SupplierInfo.Forms;
public class NewSupplierInfoFrm
{
    public Guid UserInfoId { get; set; }
    public Guid? BrandId { get; set; }
    public bool IsLegal { get; set; }
    public string? RegisterCode { get; set; }
    public string? NationalCode { get; set; }
    public string? EconomicCode { get; set; }
    public List<SupplierInfoUserInfoOtherCallNumbersFrm> lstUserInfoOtherCallNumbers { get; set; }
}
