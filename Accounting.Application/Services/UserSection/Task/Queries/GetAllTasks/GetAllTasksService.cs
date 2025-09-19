using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Task.Queries.GetAllTasks;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Common.Pagination;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Task.Queries.GetAllTasks;

public class GetAllTasksService : IGetAllTasksService
{
    private readonly IDataBaseContext _context;
    public GetAllTasksService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultAllTasksDto>> GetAllTasks(RequestAllTasksDto Request)
    {
        int rowsCount = 0;
        var AllTasksQry = _context.Tasks.OrderBy(z => z.InsertDateTime).Select(p => new ResultAllTasksDto()
        {
            Id = p.ID,
            ParentId = p.ParentId,
            Name = p.Name,
            Description = p.Description,
        });
        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        List<ResultAllTasksDto> lstResultAllTasks = new List<ResultAllTasksDto>();
        if (AllTasksQry != null)
        {
            //if (strParameter.Length == 0)
            //{
            //    lstResultAllTasks = AllTasksQry.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            //}
            //else 
            if (strParameter.Contains("All") || strParameter[0] == "")
            {
                AllTasksQry = AllTasksQry.Where(x => x.Name.Contains(strSearchValue) || x.Description.Contains(strSearchValue));
                lstResultAllTasks = AllTasksQry.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "name":
                            {
                                AllTasksQry = AllTasksQry.Where(x => x.Name.Contains(strSearchValue));
                                break;
                            }
                        case "description":
                            {
                                AllTasksQry = AllTasksQry.Where(x => x.Description.Contains(strSearchValue));
                                break;
                            }
                        default:
                            break;
                    }
                }
                lstResultAllTasks = AllTasksQry.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }

            string strMessage = "The list was returned correctly";

            return new ResultDto<List<ResultAllTasksDto>>()
            {
                Data = lstResultAllTasks,
                Message = strMessage,
                IsSuccess = true,
                ListCount = rowsCount
            };
        }
        else
        {
            string strMessage = "An error occurred while listing";

            return new ResultDto<List<ResultAllTasksDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultAllTasksDto>(),
                ListCount = rowsCount
            };
        }
    }
}