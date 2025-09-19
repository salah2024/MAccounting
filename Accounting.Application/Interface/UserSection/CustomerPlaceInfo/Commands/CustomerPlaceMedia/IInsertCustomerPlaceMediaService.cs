using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.CustomerPlaceMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.CustomerPlaceMedia;

public interface IInsertCustomerPlaceMediaService
{
    ResultDto InsertCustomerPlaceMedia(NewCustomerPlaceMediaFrm request);
}