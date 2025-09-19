using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllCategoryTreeModelForProductModelSellFactor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllCategoryForProductModelSellFactor;
using Accounting.Common.LoggedSave;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllCategoryTreeModelForProductModelSellFactor
{
    public class GetAllCategoryTreeModelForProductModelSellFactorService: IGetAllCategoryTreeModelForProductModelSellFactorService
    {
        private IDataBaseContext _context;
        private IAppLogService _appLogService;

        public GetAllCategoryTreeModelForProductModelSellFactorService(IDataBaseContext context, IAppLogService appLogService)
        {
            _context = context;
            _appLogService = appLogService;
        }
        public ResultDto<List<ResultGetAllCategoryTreeModelForProductModelSellFactorDto>> GetAllCategoryTreeModelForProductModelSellFactor(ResultGetTokenDto resultGetTokenDto)
        {
            Guid LanguageId = Guid.Parse(LangId);
            List<ResultGetAllCategoryTreeModelForProductModelSellFactorDto> lstAllCategory =
                new List<ResultGetAllCategoryTreeModelForProductModelSellFactorDto>();
            var res = GetResult(null, lstAllCategory, LanguageId);
            return new ResultDto<List<ResultGetAllCategoryTreeModelForProductModelSellFactorDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = res
            };
        }
        private List<ResultGetAllCategoryTreeModelForProductModelSellFactorDto> 
            GetResult(Guid? parentId, List<ResultGetAllCategoryTreeModelForProductModelSellFactorDto> lstCategory,Guid LanguageId)
        {
            var result = _context.Categories.Where(c => c.ParentId == parentId).ToList();
            foreach (var Item in result)
            {
                bool checkParent = _context.Categories.Any(c => c.ParentId != Item.ID);
                if (checkParent)
                {
                    ResultGetAllCategoryTreeModelForProductModelSellFactorDto cat =
                        new ResultGetAllCategoryTreeModelForProductModelSellFactorDto()
                        {
                            Id = Item.ID,
                            ParentId = Item.ParentId,
                            Code = Item.Code,
                            Description = Item.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ? Item.Description :
                                Item.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description,
                            IsActive = Item.IsActive,
                            Name = Item.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() == null ? Item.Name :
                                Item.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name,
                        };
                    lstCategory.Add(cat);
                    GetResult(Item.ID, lstCategory,LanguageId);
                }
                else
                {
                    ResultGetAllCategoryTreeModelForProductModelSellFactorDto cat =
                        new ResultGetAllCategoryTreeModelForProductModelSellFactorDto()
                        {
                            Id = Item.ID,
                            ParentId = Item.ParentId,
                            Code = Item.Code,
                            Description = Item.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ? Item.Description:
                                Item.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Description,
                            IsActive = Item.IsActive,
                            Name = Item.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ? Item.Name:
                                Item.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name,
                        };
                    lstCategory.Add(cat);
                }
            }
            return lstCategory;
        }
    }
}
