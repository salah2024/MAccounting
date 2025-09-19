namespace Accounting.Application.Services.Common.CheckPropertySubProperty;

public static class CheckPropertySubProperty
{
    public static bool CheckProductModelPropertySubproperty(List<Guid> lstPMSPropertySubPropertyId, List<Guid> lstRequestPS)
    {
            if (lstPMSPropertySubPropertyId.Count != lstRequestPS.Count)
            {
                return false;
            }
            foreach (var PMSPS in lstPMSPropertySubPropertyId)
            {
                bool blnCheck = false;
                foreach (var RequestPS in lstRequestPS)
                {
                    if (PMSPS == RequestPS)
                    {
                        blnCheck = true;
                        break;
                    }
                }
                if (!blnCheck)
                {
                    return false;
                }
            }
            return true;
        }
}