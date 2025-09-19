using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Guilds.Queries.GetAllGuilds;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuilds;

public class GetAllGuildsService : IGetAllGuildsService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public GetAllGuildsService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<ResultDto<List<ResultGetAllGuildsDto>>> GetAllGuilds(RequestGetAllGuildsDto Request)
    {
        int rowsCount = 0;
        Guid languageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();//Guid.Parse(resultGetTokenDto.LanguageId);
        var qryAllGuilds = _context.Guilds.Select(p => new ResultGetAllGuildsDto()
        {
            Name = p.GuildsTranslates.Where(x => x.LanguageId == languageId)
                .Select(x => x.Name)
                .FirstOrDefault() ?? p.Name,
            Description = p.GuildsTranslates.FirstOrDefault(x => x.LanguageId == languageId) != null ?
                p.GuildsTranslates.FirstOrDefault(x => x.LanguageId == languageId).Description : p.Description,
            GuildsId = p.ID,
        }).AsQueryable();

        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        List<ResultGetAllGuildsDto> lstAllGuildses = new List<ResultGetAllGuildsDto>();
        if (qryAllGuilds != null)
        {
            //if (strParameter.Length == 0)
            //{
            //    lstAllGuildses = lstAllGuildses.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            //}
            //else 
            if (strParameter.Contains("All") || strParameter[0] == "")
            {
                qryAllGuilds = qryAllGuilds.Where(x => x.Name.Contains(strSearchValue) || x.Description.Contains(strSearchValue));
                lstAllGuildses = qryAllGuilds.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "name":
                            {
                                qryAllGuilds = qryAllGuilds.Where(x => x.Name.Contains(strSearchValue));
                                break;
                            }
                        case "description":
                            {
                                qryAllGuilds = qryAllGuilds.Where(x => x.Description.Contains(strSearchValue));
                                break;
                            }
                        default:
                            break;
                    }
                }
                lstAllGuildses = await qryAllGuilds.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToListAsync();
            }

            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllGuildsDto>>()
            {
                Data = lstAllGuildses,
                IsSuccess = true,
                Message = strMessage,
                ListCount = rowsCount
            };
        }
        else
        {
            string strMessage = "An error occurred while listing";
            return new ResultDto<List<ResultGetAllGuildsDto>>()
            {
                Data = new List<ResultGetAllGuildsDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}