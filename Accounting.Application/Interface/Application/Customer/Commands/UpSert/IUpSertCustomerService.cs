using Accounting.Application.Services.Application.Customer.Commands.UpSert;
using Accounting.Application.Services.Application.Customer.Forms;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.Application.Customer.Commands.UpSert;

public interface IUpsertCustomerService
{
    /// <summary>
    /// درج و ویرایش مشتری
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<ResultDto<ResultUpsertCustomerDto>> ExecuteAsync(UpsertCustomerFrm request);
}