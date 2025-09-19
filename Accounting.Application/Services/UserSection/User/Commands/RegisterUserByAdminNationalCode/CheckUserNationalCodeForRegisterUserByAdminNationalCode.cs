using Accounting.Application.Interface.OtherSection.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.User.Commands.RegisterUserByAdminNationalCode
{
    public class CheckUserNationalCodeForRegisterUserByAdminNationalCode
    {
        private readonly IDataBaseContext _context;
        public CheckUserNationalCodeForRegisterUserByAdminNationalCode(IDataBaseContext context)
        {
            _context = context;
        }

        public List<ResultCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto> CheckUserFieldsForRegister(RequestCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto Request)
        {
            List<ResultCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto> lstResult = new List<ResultCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto>();
            ResultCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto ResultNationalCode = CheckNationalCode(Request);
            lstResult.Add(ResultNationalCode);
            ResultCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto NationalCodeDuplicate = CheckIsNationalCodeDuplicate(Request);
            lstResult.Add(NationalCodeDuplicate);
            return lstResult;
        }

        public ResultCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto CheckIsNationalCodeDuplicate(RequestCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto Request)
        {
            try
            {
                var User = _context.UserInfos.Include(x => x.UserIdentity).Where(x => x.UserIdentity.UserName == Request.NationalCode).FirstOrDefault();
                if (User != null)
                {
                    return new ResultCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto
                    {
                        Status = false,
                        Message = "NationalCode is duplicate"
                    };
                }
                else
                {
                    return new ResultCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto
                    {
                        Status = true,
                        Message = ""
                    };
                }
            }
            catch (Exception)
            {
                return new ResultCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto
                {
                    Status = false,
                    Message = "Error"
                };
            }
        }

        public ResultCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto CheckNationalCode(RequestCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto Request)
        {
            string strMessage = "";
            bool blnCheck = false;
            try
            {
                char[] chArray = Request.NationalCode.ToCharArray();
                int[] numArray = new int[chArray.Length];
                for (int i = 0; i < chArray.Length; i++)
                {
                    numArray[i] = (int)char.GetNumericValue(chArray[i]);
                }
                int num2 = numArray[9];
                switch (Request.NationalCode)
                {
                    case "0000000000":
                    case "1111111111":
                    case "22222222222":
                    case "33333333333":
                    case "4444444444":
                    case "5555555555":
                    case "6666666666":
                    case "7777777777":
                    case "8888888888":
                    case "9999999999":
                        strMessage = "The nationalCode is not correct";
                        break;
                }
                int num3 = ((((((((numArray[0] * 10) + (numArray[1] * 9)) + (numArray[2] * 8)) + (numArray[3] * 7)) + (numArray[4] * 6)) + (numArray[5] * 5)) + (numArray[6] * 4)) + (numArray[7] * 3)) + (numArray[8] * 2);
                int num4 = num3 - ((num3 / 11) * 11);
                if ((((num4 == 0) && (num2 == num4)) || ((num4 == 1) && (num2 == 1))) || ((num4 > 1) && (num2 == Math.Abs((int)(num4 - 11)))))
                {
                    strMessage = "The nationalCode is correct";
                    blnCheck = true;
                }
                else
                {
                    strMessage = "The nationalCode is not correct";
                }
            }
            catch (Exception)
            {
                strMessage = "The nationalCode shoud be 10 digits";
            }

            return new ResultCheckUserNationalCodeForRegisterUserByAdminNationalCodeDto
            {
                Status = blnCheck,
                Message = strMessage
            };
        }
    }
}
