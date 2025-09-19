using Accounting.Application.Services.Supplier.SupplierCircular.Commands.InsertSupplierCircular;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Forms;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.InsertNewSupplierCorrespondence;

public interface IInsertNewSupplierCorrespondenceService
{
    ResultDto<ResultInsertSupplierCircularDto> InsertNewSupplierCorrespondence(NewSupplierCorrespondenceFrm request);
}
