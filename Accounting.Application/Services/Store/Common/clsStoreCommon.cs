namespace Accounting.Application.Services.Store.Common;

public static class clsStoreCommon
{
    //public List<Guid?> GetCategories(IDataBaseContext _context,string[]? lstCategoryId, List<Guid?> lstgCategory)
    //{
    //    foreach (var CatId in lstCategoryId)
    //    {
    //        if (CatId != "")
    //        {
    //            Guid gCatId = Guid.Parse(CatId);
    //            var Category = _context.Categories.Where(x => x.ParentId == gCatId).ToList();
    //            if (Category.Count != 0)
    //            {
    //                foreach (var item in Category)
    //                {
    //                    GetCategories(item.ID.ToString().Split(','), lstgCategory);
    //                }
    //            }
    //            else
    //            {
    //                lstgCategory.Add(gCatId);
    //            }
    //        }
    //    }
    //    return lstgCategory;
    //}

    public static List<GetAllProductModelPropertySubPropertyStringDto>
        GetPropertySubPropertyNames(List<GetAllProductModelPropertySubPropertyIdsDto> lstPSIds)
    {
        List<GetAllProductModelPropertySubPropertyDto> lstPMPS =
            new List<GetAllProductModelPropertySubPropertyDto>();
        foreach (var item in lstPSIds)
        {
            GetAllProductModelPropertySubPropertyDto PS
                = new GetAllProductModelPropertySubPropertyDto();

            if (!lstPMPS.Any(x => x.PropertyId == item.PropertyId))
            {
                List<string> str = new List<string>();
                str.Add(item.SubPropertyName);
                PS.PropertyId = item.PropertyId;
                PS.PropertyName = item.PropertyName;
                PS.lstSubPropertyName = str;
                lstPMPS.Add(PS);
            }
            else
            {
                PS = lstPMPS.Where(x => x.PropertyId == item.PropertyId).FirstOrDefault();
                PS.lstSubPropertyName.Add(item.SubPropertyName);
            }
        }

        List<GetAllProductModelPropertySubPropertyStringDto> lstPMPSString =
            new List<GetAllProductModelPropertySubPropertyStringDto>();
        foreach (var P in lstPMPS)
        {
            string SubPropertys = "";
            for (int i = 0; i <= P.lstSubPropertyName.Count - 1; i++)
            {
                if ((i + 1) != P.lstSubPropertyName.Count)
                {
                    SubPropertys += P.lstSubPropertyName[i] + " , ";
                }
                else
                    SubPropertys += P.lstSubPropertyName[i];
            }
            GetAllProductModelPropertySubPropertyStringDto PSString =
                new GetAllProductModelPropertySubPropertyStringDto();
            PSString.PropertyName = P.PropertyName;
            PSString.SubPropertyNames = SubPropertys;
            lstPMPSString.Add(PSString);
        }
        return lstPMPSString;
    }
}
