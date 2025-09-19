using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Supplier.SupplierInfo.Forms;

public class UpdateSupplierInfoFrm
{
    public Guid UserInfoId { get; set; }
    public Guid? BrandId { get; set; }
    public bool IsLegal { get; set; }
    public string? RegisterCode { get; set; }
    public string? NationalCode { get; set; }
    public string? EconomicCode { get; set; }
    public List<UpdateSupplierInfoUserInfoOtherCallNumbersFrm> lstUserInfoOtherCallNumbers { get; set; }
}

public class UpdateSupplierInfoUserInfoOtherCallNumbersFrm
{
    public Guid? UserFromOtherCallNumberId { get; set; }
    public Guid? PostInPlaceTypeId { get; set; }
    public Guid? CustomerPlaceInfoId { get; set; }
    public string? Name { get; set; }
    public string Address { get; set; }
    public string Phone { get; set; }
    public string Description { get; set; }
}
