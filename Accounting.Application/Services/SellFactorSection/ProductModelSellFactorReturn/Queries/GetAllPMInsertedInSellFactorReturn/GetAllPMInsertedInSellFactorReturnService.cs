using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSellFactorReturn;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSFForSellFactorReturn;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSellFactorReturn;

public class GetAllPMInsertedInSellFactorReturnService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllPMInsertedInSellFactorReturnService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public async Task<ResultDto<List<ResultGetAllPMInsertedInSellFactorReturnDto>>> GetAllPMInsertedInSellFactorReturn(RequestGetAllPMInsertedInSellFactorReturnDto request)
    {
        var result = await _context.SellFactorReturns.Include(x => x.productModelStockSellFactorReturns)
            .ThenInclude(x => x.ProductModelStockSellFactor).ThenInclude(x => x.ProductModelStock).ThenInclude(x => x.ProductModel)
            .ThenInclude(x => x.Product).Where(x => x.SellFactorId == request.SellFactorId)
            .Select(x => new ResultGetSFRInSellFactorReturnDto
            {
                Confirm = x.Confirm,
                lstPMIInSFR = x.productModelStockSellFactorReturns.Select(x => new ResultGetAllPMInsertedInSellFactorReturnDto
                {
                    ProductModelShowName = x.ProductModelStockSellFactor.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModelStockSellFactor.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModelStockSellFactor.ProductModelStock.ProductModel.Product.Name + " - " +
                        (x.ProductModelStockSellFactor.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModelStockSellFactor.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModelStockSellFactor.ProductModelStock.ProductModel.Name.ToLower() != "withoutmodel" ? " " + x.ProductModelStockSellFactor.ProductModelStock.ProductModel.Name : ""),
                    ProductModelStockSellFactorId = x.ProductModelStockSellFactorId,
                    ReturnCount = x.ReturnCount,
                    AllCount = x.AllCount,
                    InsertDateTime = x.InsertDateTime,
                    ProductDate = x.ProductModelStockSellFactor.ProductModelStock.ProductDate,
                    ExpireDate = x.ProductModelStockSellFactor.ProductModelStock.ExpireDate
                }).ToList()
            }).ToListAsync();

        var qryResult = _context.ProductModelStockSellFactors.Where(x => x.SellFactorId == request.SellFactorId).Select(x => new ResultGetAllPMInsertedInSellFactorReturnDto
        {
            ProductModelShowName = x.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       x.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                       x.ProductModelStock.ProductModel.Product.Name + " - " +
                       (x.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       x.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                       x.ProductModelStock.ProductModel.Name.ToLower() != "withoutmodel" ? " " + x.ProductModelStock.ProductModel.Name : ""),
            ProductModelStockSellFactorId = x.ID,
            ReturnCount = 0,
            RemainCount = x.Count,
            AllCount = x.Count,
            ProductDate = x.ProductModelStock.ProductDate,
            ExpireDate = x.ProductModelStock.ExpireDate
        });
        List<ResultGetAllPMInsertedInSellFactorReturnDto> lstPM = await qryResult.ToListAsync();


        //در صورتی که قبلا لیستی برگشت نخورده باشد، کل محصولات داخل فاکتور فروش برگشت داده میشود
        if (result != null)
        {
            if (result.Count != 0)
            {
                List<clsSellFactorReturn> lstSellFactorReturn = await _context.SellFactorReturns.Include(x => x.sellFactor).Where(x => x.SellFactorId == request.SellFactorId).ToListAsync();
                List<Guid> lstSFR = lstSellFactorReturn.Select(x => x.ID).ToList();
                List<clsProductModelStockSellFactorReturn> lstPMSSFR = await _context.ProductModelStockSellFactorReturns.Where(x => lstSFR.Contains(x.SellFactorReturnId)).ToListAsync();

                List<ResultGetAllPMInsertedInSellFactorReturnDto> lstNewPMInserted = new List<ResultGetAllPMInsertedInSellFactorReturnDto>();
                foreach (var item in result)
                {
                    foreach (var SFR in item.lstPMIInSFR)
                    {
                        long lngBeforeReturnCount = 0;
                        foreach (var _PMSSFR in lstPMSSFR)
                        {
                            if (SFR.ProductModelStockSellFactorId == _PMSSFR.ProductModelStockSellFactorId)
                            {
                                lngBeforeReturnCount += _PMSSFR.ReturnCount;
                                //break;
                            }
                        }
                        SFR.RemainCount = SFR.AllCount - lngBeforeReturnCount;
                        SFR.InsertDateTime = SFR.InsertDateTime;

                        lstNewPMInserted.Add(SFR);
                    }
                }

                foreach (var item in lstPM)
                {
                    bool blnCheck = false;
                    foreach (var PMInserted in lstNewPMInserted)
                    {
                        if (item.ProductModelStockSellFactorId == PMInserted.ProductModelStockSellFactorId)
                        {
                            blnCheck = true;
                            break;
                        }
                    }
                    if (!blnCheck)
                    {
                        lstNewPMInserted.Add(item);
                    }
                }

                //List<ResultGetAllPMInsertedInSellFactorReturnDto> lstNewPMInserted1 = new List<ResultGetAllPMInsertedInSellFactorReturnDto>();
                //foreach (var item in lstNewPMInserted)
                //{
                //    bool blnCheck = false;
                //    long lngCount = 0;
                //    foreach (var newItem in lstNewPMInserted1)
                //    {
                //        if (item.ProductModelStockSellFactorId == newItem.ProductModelStockSellFactorId)
                //        {
                //            blnCheck = true;
                //            lngCount += item.ReturnCount;
                //            //break;
                //        }
                //    }
                //    if (!blnCheck)
                //    {
                //        lngCount += item.ReturnCount;
                //        item.ReturnCount = lngCount;
                //        lstNewPMInserted1.Add(item);
                //    }
                //}

                return new ResultDto<List<ResultGetAllPMInsertedInSellFactorReturnDto>>
                {
                    Data = lstNewPMInserted,
                    IsSuccess = true,
                    Message = ConstantKeys.ListMessageCorrectly
                };
            }
            else
            {
                var qryResult1 = _context.ProductModelStockSellFactors.Where(x => x.SellFactorId == request.SellFactorId).Select(x => new ResultGetAllPMInsertedInSellFactorReturnDto
                {
                    ProductModelShowName = x.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       x.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                       x.ProductModelStock.ProductModel.Product.Name + " - " +
                       (x.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       x.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                       x.ProductModelStock.ProductModel.Name.ToLower() != "withoutmodel" ? " " + x.ProductModelStock.ProductModel.Name : ""),
                    ProductModelStockSellFactorId = x.ID,
                    ReturnCount = 0,
                    RemainCount = x.Count,
                    AllCount = x.Count,
                    ProductDate = x.ProductModelStock.ProductDate,
                    ExpireDate = x.ProductModelStock.ExpireDate
                });

                List<ResultGetAllPMInsertedInSellFactorReturnDto> lstPM1 = await qryResult1.ToListAsync();
                return new ResultDto<List<ResultGetAllPMInsertedInSellFactorReturnDto>>
                {
                    Data = lstPM1,
                    IsSuccess = true,
                    Message = ConstantKeys.ListMessageCorrectly
                };
            }
        }
        else
        {
            var qryResult1 = _context.ProductModelStockSellFactors.Where(x => x.SellFactorId == request.SellFactorId).Select(x => new ResultGetAllPMInsertedInSellFactorReturnDto
            {
                ProductModelShowName = x.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModelStock.ProductModel.Product.Name + " - " +
                        (x.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModelStock.ProductModel.Name.ToLower() != "withoutmodel" ? " " + x.ProductModelStock.ProductModel.Name : ""),
                ProductModelStockSellFactorId = x.ID,
                ReturnCount = 0,
                RemainCount = x.Count,
                AllCount = x.Count,
                ProductDate = x.ProductModelStock.ProductDate,
                ExpireDate = x.ProductModelStock.ExpireDate
            });

            List<ResultGetAllPMInsertedInSellFactorReturnDto> lstPM1 = await qryResult1.ToListAsync();
            return new ResultDto<List<ResultGetAllPMInsertedInSellFactorReturnDto>>
            {
                Data = lstPM1,
                IsSuccess = true,
                Message = ConstantKeys.ListMessageCorrectly
            };
        }
    }
}


