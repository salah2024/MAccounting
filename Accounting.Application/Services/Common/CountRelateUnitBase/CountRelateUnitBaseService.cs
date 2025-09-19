using Accounting.Application.Interface.OtherSection.Context;

namespace Accounting.Application.Services.Common.CountRelateUnitBase;

public static class CountRelateUnitBaseService
{
    public static long Execute(IDataBaseContext _context, List<Guid> lstProductModelId, List<RequestForGetCountRelateUnitBase> lstCountAndProductUnit)
    {
            long lngCount = 0;
            foreach (var ProductModelId in lstProductModelId)
            {
                var AllProductModelUnits = _context.ProductModelUnits.Where(x => x.IsActive == true && x.ProductModelId == ProductModelId)
                    .OrderByDescending(x => x.Level).ToList();
                bool blnCheck = false;
                foreach (var countProductUnit in lstCountAndProductUnit)
                {
                    foreach (var item in AllProductModelUnits)
                    {
                        if (item.UnitId == countProductUnit.ProductUnitId)
                        {
                            blnCheck = true;
                        }
                        if (blnCheck)
                        {
                            lngCount += countProductUnit.Count * (item.Count == 0 ? 1 : item.Count);
                            blnCheck = false;
                        }
                    }
                }
            }
            return lngCount;
        }
}