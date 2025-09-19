using Accounting.Application.Services.SalarySection.Personnel.Commands.InsertPersonnel.ResDto;
using Accounting.Application.Services.SalarySection.Personnel.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.SalarySection.Personnel.Commands.InsertPersonnel;
public interface IInsertPersonnelService
{
    ResultDto<ResultInsertPersonnelDto> InsertPersonnel(InsertPersonnelFrm insertPersonnelRequest);
}
