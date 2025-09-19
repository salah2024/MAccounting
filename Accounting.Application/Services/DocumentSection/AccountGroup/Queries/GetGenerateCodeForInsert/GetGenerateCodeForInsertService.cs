using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.Context;
using Accounting.Application.Interface.Document.AccountGroup.Queries.GetGenerateCodeForInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Document.AccountGroup.Queries.GetGenerateCodeForInsert
{
    public class GetGenerateCodeForInsertService : IGetGenerateCodeForInsertService
    {
        private IDataBaseContext _context;

        public GetGenerateCodeForInsertService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto<ResultGetGenerateCodeDto> GetGenerateCodeForInsert()
        {
            try
            {
                decimal code = 0;
                var qurGenerateCode = _context.AccountGroups.OrderByDescending(a => a.Code)
                    .Where(b=>b.IsDeleted==false)
                    .Select(x => new ResultGetGenerateCodeDto()
                    {
                        Code = x.Code
                    }).AsQueryable();
                if (qurGenerateCode != null)
                {
                    
                    code = qurGenerateCode.FirstOrDefault().Code + 1;
                }
                else
                    code = 1;

                return new ResultDto<ResultGetGenerateCodeDto>()
                {
                    IsSuccess = true,
                    Message = "The code was returned correctly",
                    Data = new ResultGetGenerateCodeDto()
                    {
                        Code = code
                    }
                };

            }
            catch 
            {
                return new ResultDto<ResultGetGenerateCodeDto>()
                {
                    IsSuccess = false,
                    Message = "Error in system",
                    Data = new ResultGetGenerateCodeDto()
                    
                };
            }
        }
    }
}
