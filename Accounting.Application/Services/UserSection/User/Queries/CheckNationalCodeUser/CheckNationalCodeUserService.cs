using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.CheckNationalCodeUser;
using Accounting.Application.Services.UserSection.Common.CheckNationalCode;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.UserSection.User.Queries.CheckNationalCodeUser
{
    public class CheckNationalCodeUserService : ICheckNationalCodeUserService
    {
        private readonly IDataBaseContext _context;
        public CheckNationalCodeUserService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto CheckNationalCodeUser(UserCheckNationalCodeFrm frmInputNationalCode)
        {
            try
            {
                CheckValidNationalCode checkValidNationalCode = new CheckValidNationalCode(_context);
                requestCheckExistNationalCodeDto checkExistNationalCode = new requestCheckExistNationalCodeDto()
                {
                    NationalCode = frmInputNationalCode.NationalCode
                };
                RequestCheckValidNationalCodeDto requestCheckValidNational = new RequestCheckValidNationalCodeDto()
                {
                    NationalCode = frmInputNationalCode.NationalCode
                };
                ResultCheckValidNationalCodeDto resultCheckValidNational =
                    checkValidNationalCode.CheckNationalCode(requestCheckValidNational);

                if (resultCheckValidNational.blnCheck)
                {
                    resultCheckExistNationalCodeDto resultCheckExistNationalCodeDto =
                        checkValidNationalCode.checkExistNationalCode(checkExistNationalCode);
                    if (!resultCheckExistNationalCodeDto.isExist)
                    {
                        return new ResultDto()
                        {
                            IsSuccess = true,
                        };
                    }
                    else
                    {
                        return new ResultDto()
                        {
                            IsSuccess = false,
                            Message = resultCheckExistNationalCodeDto.Message
                        };
                    }
                }
                else
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = resultCheckValidNational.Message
                    };
                }
            }
            catch (Exception)
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "Error In system"
                };
            }
        }
    }
}
