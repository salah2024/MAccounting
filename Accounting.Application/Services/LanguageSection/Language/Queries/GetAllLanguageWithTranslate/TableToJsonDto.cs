using System.Data;
using Nancy.Json;

namespace Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguageWithTranslate;

public static class TableToJsonDto
{
    public static Dictionary<string, object> DataTableToJSONWithJavaScriptSerializer(DataSet ds)
    {
        JavaScriptSerializer serializer = new JavaScriptSerializer();
        Dictionary<string, object> root = new Dictionary<string, object>();
        Dictionary<string, object> table;
        Dictionary<string, object> data;
        foreach (DataTable dt in ds.Tables)
        {
            table = new Dictionary<string, object>();
            foreach (DataRow dr in dt.Rows)
            {
                data = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    data.Add(col.ColumnName, dr[col]);
                }
                table.Add("translation",data);
            }
            root.Add(dt.TableName, table);
        }
        return root;
    }
}