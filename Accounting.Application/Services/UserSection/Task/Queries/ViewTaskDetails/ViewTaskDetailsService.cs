using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Task.Queries.ViewTaskDetails;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Task.Queries.ViewTaskDetails;

public class ViewTaskDetailsService: IViewTaskDetailsService
{
    private readonly IDataBaseContext _context;
    public ViewTaskDetailsService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultTaskForDetailsDto> ViewTaskDetails(RequestTaskForDetailsDto Request)
    {
        var qryTask = _context.Tasks.Where(x => x.ID == Request.TaskId)
            .Select(p => new ResultTaskForDetailsDto()
            {
                Name = p.Name,
                Description = p.Description,
            }).AsQueryable();
        if (qryTask.Count() != 0)
        {
            string strMessage = "The record found";

            ResultTaskForDetailsDto ResultTask = qryTask.FirstOrDefault();
            return new ResultDto<ResultTaskForDetailsDto>()
            {
                Data = ResultTask,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = "The record was not found";

            return new ResultDto<ResultTaskForDetailsDto>()
            {
                Data = new ResultTaskForDetailsDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }

}