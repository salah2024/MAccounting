using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Task.Queries.GetTaskWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Task.Queries.GetTaskWithId;

public class GetTaskWithIdService: IGetTaskWithIdService
{
    private readonly IDataBaseContext _context;
    public GetTaskWithIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultTaskDto> GetTaskWithId(RequestTaskDto Request)
    {
        var qryTask = _context.Tasks.Where(x => x.ID == Request.TaskId)
            .Select(p => new ResultTaskDto()
            {
                Name = p.Name,
                Description = p.Description,
            }).AsQueryable();
        if (qryTask.Count() != 0)
        {
            string strMessage = "The record found";

            ResultTaskDto ResultTask = qryTask.FirstOrDefault();
            return new ResultDto<ResultTaskDto>()
            {
                Data = ResultTask,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = "The record was not found";

            return new ResultDto<ResultTaskDto>()
            {
                Data = new ResultTaskDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}