using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductForProductModelSellFactor;
using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductForProductModelSellFactor
{
    public class GetAllProductForProductModelSellFactorService: IGetAllProductForProductModelSellFactorService
    {
        private IDataBaseContext _context;
        private IAppLogService _appLogService;

        public GetAllProductForProductModelSellFactorService(IDataBaseContext context, IAppLogService appLogService)
        {
            _context = context;
            _appLogService = appLogService;
        }
        /// <summary>
        /// CategoryId
        /// بعنوان ورودی ارسال گردد و در شرط کویری قرار گیرد
        /// </summary>
        /// <returns></returns>
        public ResultDto<List<ResultGetAllProductForProductModelSellFactorDto>> GetAllProductForProductModelSellFactor(string LangId)
        {
            Guid LanguageId = Guid.Parse(LangId);
            var result = _context.Products.Select(item => new ResultGetAllProductForProductModelSellFactorDto()
            {
                ProductId = item.ID,
                Code = item.Code,
                Description = item.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ? item.Description :
                            item.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description,
                ////
                ///نیازی به این فیلد نیست
                InsertDateTime = item.InsertDateTime,
                ///
                ///نیازی به برگشت این فیلد نیست ولی در شرط کویری محصولات فعال برگشت داده شوند
                IsActive = item.IsActive,
                Name = item.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ? item.Name :
                            item.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name,
                NickName = item.NickName
            }).ToList();

            return new ResultDto<List<ResultGetAllProductForProductModelSellFactorDto>>()
            {
                IsSuccess = true,
                Message = "true",
                Data = result
            };
        }
    }
}
