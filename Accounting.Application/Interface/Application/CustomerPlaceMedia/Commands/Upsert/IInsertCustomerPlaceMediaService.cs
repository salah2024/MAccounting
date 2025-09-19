using Accounting.Application.Services.Application.CustomerPlaceMedia.Commands.Upsert;
using Accounting.Application.Services.Application.CustomerPlaceMedia.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.CustomerPlaceMedia.Commands.Upsert;

public interface IUpsertCustomerPlaceMediaService
{
    MediaResultAppDto<ResultUpsertCustomerPlaceMediaDto> UpsertCustomerPlaceMedia(InsertCustomerPlaceMediaFrm lstReqFrm);
}