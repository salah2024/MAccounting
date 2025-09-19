using Nancy.Json;
using System.Data;

namespace Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;

public  static class TableToJsonDto
{
    public static Dictionary<string, object> DataTableToJSONWithJavaScriptSerializer(DataTable tb)
    {
        JavaScriptSerializer serializer = new JavaScriptSerializer();
        //Dictionary<string, object> root = new Dictionary<string, object>();
        Dictionary<string, object> table = new Dictionary<string, object>();
        //Dictionary<string, object> data = new Dictionary<string, object>();
        List<string> data= new List<string>();
        var i = 0;
        foreach (DataRow dr in tb.Rows)
        {
                
            //data.Add(i++.ToString(),dr[0].ToString());
            data.Add(dr[0].ToString()); //list
               
        }
        table.Add(tb.TableName, data);
        return table;

    }
}