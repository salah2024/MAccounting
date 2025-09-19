using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Guild.Queries;
using Accounting.Application.Services.Store.Brand.Queries.GetAllBrandForStore;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Store.Guild.Queries.GetAllGuildsForStore;

public class GetAllGuildsForStoreService(IDataBaseContext context) : IGetAllGuildsForStoreService
{
    private IDataBaseContext _context = context;
    public ResultDto<List<ResultGetAllGuildForStoreDto>> GetAllGuildForStore(AllGuildForStoreDto Request)
    {
        Guid LanguageId = _context.BaseInfos.Where(x => x.Name.ToLower() == Request.LangName.ToLower()).FirstOrDefault().ID;
        List<ResultGetAllGuildForStoreDto> Guilds = new List<ResultGetAllGuildForStoreDto>();
        if (Request.UserId != null)
        {
            Guilds = _context.CustomerPlaceInfoGuilds.Include(x => x.Guild).Include(x=>x.CustomerPlaceInfo).Where(x => x.CustomerPlaceInfo.UserInfoId == Request.UserId)
                .Select(x => new ResultGetAllGuildForStoreDto()
            {
                Id = x.Guild.ID,
                Name = x.Guild.GuildsTranslates != null ? x.Guild.GuildsTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    x.Guild.GuildsTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Guild.Name : "",
                FileName = x.Guild.GuildMedias != null ? x.Guild.GuildMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName : "",
                FilePath = x.Guild.GuildMedias != null ? x.Guild.GuildMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath : "",
            }).AsQueryable().ToList();
        }
        else {
            Guilds = _context.Guilds.Select(x => new ResultGetAllGuildForStoreDto()
            {
                Id = x.ID,
                Name = x.GuildsTranslates != null ? x.GuildsTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       x.GuildsTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : x.Name : "",
                FileName = x.GuildMedias != null ? x.GuildMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FileName : "",
                FilePath = x.GuildMedias != null ? x.GuildMedias.OrderBy(x => x.Order).FirstOrDefault().Media.FilePath : "",
            }).AsQueryable().ToList();
        }
        return new ResultDto<List<ResultGetAllGuildForStoreDto>>()
        {
            IsSuccess = true,
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            Data = Guilds,
            ListCount = Guilds.Count()
        };
    }
}