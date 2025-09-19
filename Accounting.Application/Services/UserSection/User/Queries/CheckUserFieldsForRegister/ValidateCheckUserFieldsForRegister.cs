using Accounting.Application.Interface.OtherSection.Context;

namespace Accounting.Application.Services.UserSection.User.CheckUserFieldsForRegister;

public class ValidateCheckUserFieldsForRegister
{
    private readonly IDataBaseContext _context;
    public ValidateCheckUserFieldsForRegister(IDataBaseContext context)
    {
        _context = context;
    }
    public List<ResultCheckUserFieldsForRegisterDto> CheckUserFieldsForRegister(RequestCheckUserFieldsForRegisterDto Request)
    {
        List<ResultCheckUserFieldsForRegisterDto> lstResult = new List<ResultCheckUserFieldsForRegisterDto>();
        ResultCheckUserFieldsForRegisterDto ResultPercentOff = CheckPercentOff(Request);
        lstResult.Add(ResultPercentOff);
        return lstResult;
    }

    public ResultCheckUserFieldsForRegisterDto CheckPercentOff(RequestCheckUserFieldsForRegisterDto Request)
    {
        string strMessage = "";
        bool blnCheck = false;
        try
        {
            if (Request.PercentOff>100 || Request.PercentOff<0)
            {
                strMessage = "Percent Off range shoud be 0 to 100";
                blnCheck = false;
            }
            else
            {
                blnCheck = true;
            }
        }
        catch (Exception)
        {
            strMessage = "Error Wher Check PercentOff";
        }

        return new ResultCheckUserFieldsForRegisterDto
        {
            Status = blnCheck,
            Message = strMessage
        };
    }
}