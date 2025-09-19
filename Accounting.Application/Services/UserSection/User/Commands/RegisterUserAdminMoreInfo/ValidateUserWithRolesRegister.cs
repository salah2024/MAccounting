using Accounting.Application.Services.User.Forms;
using Accounting.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.User.Commands.RegisterUserAdmin
{
    public class ValidateUserWithRolesRegister
    {
        public List<ValidatorCheck> CheckUserWithRolesFields(RegisterUserAdminMoreInfoFrm Request)
        {
            List<ValidatorCheck> lstvalidatorChecks = new List<ValidatorCheck>();
            ValidatorCheck validatorCheck = new ValidatorCheck();
            if (Request.NationalCode == null || Request.NationalCode == string.Empty)
            {
                validatorCheck.FieldName = "کد ملی";
                validatorCheck.FieldDataBaseName = "NationalCode";
                validatorCheck.FieldError = "کد ملی وارد شده نامعتبر میباشد";
                lstvalidatorChecks.Add(validatorCheck);
            }
            return lstvalidatorChecks;
        }
    }
}
