using System.Data;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.Language.Queries.GetAllLanguageWithTranslate;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguageWithTranslate;

public class GetAllLanguageWithTranslateService : IGetAllLanguageWithTranslateService
{
    private IDataBaseContext _context;

    public GetAllLanguageWithTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<Dictionary<string, object>> GetAllLanguageWithTranslate()
    {
        //try
        //{
        var result = _context.BaseInfos.Include(x=>x.BaseInfoType)
            .Where(x=>x.BaseInfoType.Name.ToLower()=="language").Select(l => new ResultGetAllLanguageWithKeyValueDto()
            {
                LanguageName = l.Name,
                LstKeyValue = _context.Language_LanguageKeyValues.Where(lv => lv.LanguageId == l.ID).Select(x =>
                    new ResultGetAllKeyValueDto()
                    {
                        Key = x.languageKeyValue.Name.ToLower(),
                        Value = x.Equal
                    }).ToList()
            }).ToList();

        DataSet dataSet = new DataSet();

        foreach (var itemRes in result)
        {
            DataTable table = new DataTable(itemRes.LanguageName);
            foreach (var item1 in itemRes.LstKeyValue)
            {
                table.Columns.Add(item1.Key);
            }

            DataRow row = table.NewRow();
            for (int i = 0; i < itemRes.LstKeyValue.Count; i++)
            {
                row[i] = itemRes.LstKeyValue[i].Value;
            }
            table.Rows.Add(row);

            dataSet.Tables.Add(table);
            table.Dispose();
        }

        Dictionary<string, object> str = TableToJsonDto.DataTableToJSONWithJavaScriptSerializer(dataSet);
        return new ResultDto<Dictionary<string, object>>()
        {
            IsSuccess = true,
            Message = "لیست زبان های موجود در سیستم با موفقیت ایجاد گردید",
            Data = str
        };
        //}
        //catch (Exception ex)
        //{
        //    return new ResultDto<Dictionary<string, object>>()
        //    {
        //        IsSuccess = false,
        //        Message = "خطای ناشناخته ! مجددا تلاش نمایید",
        //        Data = new Dictionary<string, object>()
        //    };
        //}
    }

}