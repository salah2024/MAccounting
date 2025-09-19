using Accounting.Application.Services.Supplier.SupplierCircular.Forms;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Supplier.SupplierCircular.Commands.InsertNewSupplierCircularMedias;

public interface IInsertNewSupplierCircularMediasService
{
    ResultDto InsertSupplierCircularMedia(NewSupplierCircularMediaFrm request);
}
