using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common;
using Accounting.Domain.Entities.UserManager;
using Accounting.Application.Services.UserSection.Customer.Forms;
using Accounting.Application.Services.UserSection.Common.CheckNationalCode;
using Accounting.Application.Services.Application.Customer.Forms;

namespace Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomer;

public class ValidateCustomerInsert
{
    public List<ValidatorCheck> CheckUserName(CustomerInsertFrm customerInsert, IDataBaseContext _context)
    {
        List<ValidatorCheck> lstvalidatorChecks = new List<ValidatorCheck>();
        ValidatorCheck validatorCheck = new ValidatorCheck();
        clsUserIdentity userIdentity = _context.UserIdentities.Where(x => x.UserName == customerInsert.NationalCode).FirstOrDefault();
        if (userIdentity != null)
        {
            validatorCheck.FieldName = "UserName";
            validatorCheck.FieldDataBaseName = "UserName";
            validatorCheck.FieldError = "The username is duplicated";
            lstvalidatorChecks.Add(validatorCheck);
        }
        return lstvalidatorChecks;
    }
    public List<ValidatorCheck> CheckUserNameApp(UpsertCustomerFrm customerInsert, IDataBaseContext _context)
    {
        List<ValidatorCheck> lstvalidatorChecks = new List<ValidatorCheck>();
        ValidatorCheck validatorCheck = new ValidatorCheck();
        clsUserIdentity userIdentity = _context.UserIdentities.Where(x => x.UserName == customerInsert.NationalCode).FirstOrDefault();
        if (userIdentity != null)
        {
            validatorCheck.FieldName = "UserName";
            validatorCheck.FieldDataBaseName = "UserName";
            validatorCheck.FieldError = "The username is duplicated";
            lstvalidatorChecks.Add(validatorCheck);
        }
        return lstvalidatorChecks;
    }
    public List<ValidatorCheck> CheckNationalCode(CustomerInsertFrm customerInsert, IDataBaseContext _context)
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
            validatorCheck.FieldName = "NationalCode";
            validatorCheck.FieldDataBaseName = "NationalCode";
            validatorCheck.FieldError = ResultCheckValidNationalCode.Message;
            lstvalidatorChecks.Add(validatorCheck);
        }
        else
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
        return lstvalidatorChecks;
    }
    public List<ValidatorCheck> CheckNationalCodeApp(UpsertCustomerFrm customerInsert, IDataBaseContext _context)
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
            validatorCheck.FieldName = "NationalCode";
            validatorCheck.FieldDataBaseName = "NationalCode";
            validatorCheck.FieldError = ResultCheckValidNationalCode.Message;
            lstvalidatorChecks.Add(validatorCheck);
        }
        else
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
        return lstvalidatorChecks;
    }
}