using Accounting.Application.Services.Application.Customer.Commands.UpSert;
using Accounting.Application.Services.Application.Customer.Commands.UpsertRaco;
using Accounting.Application.Services.Application.Customer.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Customer.Commands.UpsertRaco;

public interface IUpsertCustomerRacoService
{
    /// <summary>
    /// درج و ویرایش مشتری
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<ResultDto<ResultUpsertCustomerRacoDto>> ExecuteAsync(UpsertCustomerRacoFrm request);
}