using Accounting.Application.Services.UserSection.User.Queries.GetUserAllDetailsForEdit;
using Accounting.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetUserAllDetailsForEdit
{
    public interface IGetUserAllDetailsForEditService
    {
        public ResultDto<ResultUserAllDetailsForEditDto> GetUserAllDetailsForEdit(RequestGetUserAllDetailsForEditDto Request);
    }
}
