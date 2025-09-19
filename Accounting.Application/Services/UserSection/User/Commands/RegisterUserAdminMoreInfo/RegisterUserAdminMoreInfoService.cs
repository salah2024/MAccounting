using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Commands.RegisterUserAdminMoreInfo;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.CreditLimitForCustomer;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.UserManager;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Commands.RegisterUserAdminMoreInfo;

public class RegisterUserAdminMoreInfoService: IRegisterUserAdminMoreInfoService
{
    private readonly IDataBaseContext _context;
    public RegisterUserAdminMoreInfoService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto RegisterUserAdminMoreInfo(RegisterUserAdminMoreInfoFrm Request)
    {
        //RequestCheckUserFieldsForRegisterDto requestCheckNationalCodeDto = new RequestCheckUserFieldsForRegisterDto()
        //{
        //    PercentOff=Request.PercentOff,
        //};
        //ValidateCheckUserFieldsForRegister validateCheckUserFieldsForRegister = new ValidateCheckUserFieldsForRegister(_context);
        //List<ResultCheckUserFieldsForRegisterDto> resultCheckUserFieldsForRegister = validateCheckUserFieldsForRegister.CheckUserFieldsForRegister(requestCheckNationalCodeDto);

        //bool Check = true;
        //string strErrorMessages = "";
        //foreach (var item in resultCheckUserFieldsForRegister)
        //{
        //    if (item.Status==false)
        //    {
        //        Check = false;
        //        strErrorMessages +=item.Message+" - ";
        //    }
        //}
        //if (!Check)
        //{
        //    return new ResultDto<ResultRegisterUserWithRolesDto>
        //    {
        //        IsSuccess = false,
        //        Message = strErrorMessages,
        //        Data = new ResultRegisterUserWithRolesDto(),
        //    };
        //}
        //else
        //{
        //clsUserInfo user = new clsUserInfo
        //{
        //    //FirstName = Request.FirstName,
        //    //LastName = Request.LastName,
        //    Email = Request.Email,
        //    DisplayName = Request.DisplayName,
        //    BirthDate = Request.BirthDate,
        //    //Mobile = Request.Mobile,
        //    //NationalCode = Request.NationalCode,
        //    LanguageId=Request.LanguageId,
        //    Gender=Request.Gender,
        //};
        //_context.UserInfos.Add(user);

        Guid UserId = new Guid();
        clsUserInfo currentUserInfo = _context.Users.FirstOrDefault(x => x.Id == Request.UserId);
        if (currentUserInfo != null)
        {
            PersianCalendar pc = new PersianCalendar();
            DateTime DtBirthDate = new DateTime();
            if (Request.BirthDate != "")
            {
                string[] ShamsiDateFromDate = Request.BirthDate.Split('/');
                int YearFromDate = int.Parse(ShamsiDateFromDate[0]);
                int MonthFromDate = int.Parse(ShamsiDateFromDate[1]);
                int DayFromDate = int.Parse(ShamsiDateFromDate[2]);
                DateTime DtTemp = new DateTime(YearFromDate, MonthFromDate, DayFromDate, pc);
                DtBirthDate = new DateTime(DtTemp.Year, DtTemp.Month, DtTemp.Day);
            }
            currentUserInfo.Email = Request.Email;
            currentUserInfo.DisplayName = Request.DisplayName;
            currentUserInfo.BirthDate = DtBirthDate;
            currentUserInfo.LanguageId = Request.LanguageId;
            currentUserInfo.Gender = Request.Gender;
            UserId = currentUserInfo.Id;

            var CurrentuserPercentOff = _context.UserPercentOffs.Where(x => x.UserInfoId == UserId).FirstOrDefault();
            if (CurrentuserPercentOff != null)
            {
                if (CurrentuserPercentOff.PercentOff != Request.PercentOff)
                {
                    CurrentuserPercentOff.IsDeleted = true;
                    CurrentuserPercentOff.RemoveDateTime = DateTime.Now;
                    clsUserPercentOff userPercentOff = new clsUserPercentOff
                    {
                        UserInfoId = UserId,
                        PercentOff = Request.PercentOff,
                    };
                    _context.UserPercentOffs.Add(userPercentOff);
                }
            }
            else
            {
                clsUserPercentOff userPercentOff = new clsUserPercentOff
                {
                    UserInfoId = UserId,
                    PercentOff = Request.PercentOff,
                };
                _context.UserPercentOffs.Add(userPercentOff);
            }

            var AllCreditLimitForCustomer = _context.CreditLimitForCustomers
                .Where(x => x.UserInfoId == UserId && x.IsActive == true).ToList();
            if (AllCreditLimitForCustomer.Count != 0)
            {
                foreach (var item in AllCreditLimitForCustomer)
                {
                    item.IsActive = false;
                    item.UpdateDateTime = DateTime.Now;
                }
            }
            foreach (var item in Request.lstCreditLimitForCustomer)
            {
                clsCreditLimitForCustomer creditLimitForCustomer = new clsCreditLimitForCustomer()
                {
                    UserInfoId = UserId,
                    Amount = item.Amount,
                    IsCash = item.IsCash,
                    IsActive = true,
                    //Date = item.Date,
                };
                _context.CreditLimitForCustomers.Add(creditLimitForCustomer);
            }
            _context.SaveChanges();

            string strMessage = "insert was done correctly";
            return new ResultDto
            {
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            return new ResultDto
            {
                IsSuccess = true,
                Message = "the user was not found",
            };
        }
    }
}