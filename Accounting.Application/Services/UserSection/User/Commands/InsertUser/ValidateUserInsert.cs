using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common;
using Accounting.Domain.Entities.UserManager;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Application.Services.UserSection.Common.CheckNationalCode;

namespace Accounting.Application.Services.UserSection.User.Commands.InsertUser;

public class ValidateUserInsert
{
    public List<ValidatorCheck> CheckUserName(UserInsertFrm UserInsert, IDataBaseContext _context)
    {
        List<ValidatorCheck> lstvalidatorChecks = new List<ValidatorCheck>();
        ValidatorCheck validatorCheck = new ValidatorCheck();
        clsUserIdentity userIdentity = _context.UserIdentities.Where(x => x.UserName == UserInsert.Mobile).FirstOrDefault();
        if (userIdentity != null)
        {
            validatorCheck.FieldName = "Mobile";
            validatorCheck.FieldDataBaseName = "Mobile";
            validatorCheck.FieldError = "The Mobile number is duplicated";
            lstvalidatorChecks.Add(validatorCheck);
        }
        return lstvalidatorChecks;
    }

    public List<ValidatorCheck> CheckNationalCode(UserInsertFrm customerInsert, IDataBaseContext _context)
    {
        List<ValidatorCheck> lstvalidatorChecks = new List<ValidatorCheck>();
        ValidatorCheck validatorCheck = new ValidatorCheck();
        CheckValidNationalCode nationalCodeCheck = new CheckValidNationalCode(_context);
        RequestCheckValidNationalCodeDto requestCheckValidNationalCode = new RequestCheckValidNationalCodeDto
        {
            NationalCode = customerInsert.NationalCode,
        };
        ResultCheckValidNationalCodeDto ResultCheckValidNationalCode =
            nationalCodeCheck.CheckNationalCode(requestCheckValidNationalCode);
        if (ResultCheckValidNationalCode.blnCheck)
        {
            ResultCheckValidNationalCode =
                nationalCodeCheck.checkExistNationalCode(requestCheckValidNationalCode);
            if (ResultCheckValidNationalCode.blnCheck)
            {
                validatorCheck.FieldName = "NationalCode";
                validatorCheck.FieldDataBaseName = "NationalCode";
                validatorCheck.FieldError = ResultCheckValidNationalCode.Message;
                lstvalidatorChecks.Add(validatorCheck);
            }
        }
        else
        {
            validatorCheck.FieldName = "NationalCode";
            validatorCheck.FieldDataBaseName = "NationalCode";
            validatorCheck.FieldError = ResultCheckValidNationalCode.Message;
            lstvalidatorChecks.Add(validatorCheck);
        }
        return lstvalidatorChecks;
    }
}