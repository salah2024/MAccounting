using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAccountingHeadRequiredDetailedFields;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAccountingHeadRequiredDetailedFields;

public interface IGetAccountingHeadRequiredDetailedFieldsFromBIService
{
    ResultDto<List<ResultGetAllRequiredDetailedFieldsDto>> GetAccountingHeadRequiredDetailedFieldsFromBI();
}
