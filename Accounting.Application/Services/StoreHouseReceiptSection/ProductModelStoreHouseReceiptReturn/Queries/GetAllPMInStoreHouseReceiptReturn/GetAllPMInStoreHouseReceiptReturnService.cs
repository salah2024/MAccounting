using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInStoreHouseReceiptReturn;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSellFactorReturn;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptReturn.Queries.GetAllPMInStoreHouseReceiptReturn;

public class GetAllPMInStoreHouseReceiptReturnService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllPMInStoreHouseReceiptReturnService
{

    private readonly IDataBaseContext _context = context;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();

    public async Task<ResultDto<List<ResultGetAllPMInStoreHouseReceiptReturnDto>>> GetAllPMInStoreHouseReceiptReturn(RequestGetAllPMInStoreHouseReceiptReturnDto request)
    {
        var result = await _context.StoreHouseReceiptReturns.Include(x => x.productModelStoreHouseReceiptReturns)
            .ThenInclude(x => x.ProductModelStoreHouseReceipt).ThenInclude(x => x.ProductModel)
            .ThenInclude(x => x.Product).Where(x => x.StoreHouseReceiptId == request.StoreHouseReceiptId)
            .Select(x => new ResultGetSHRRInStoreHouseReceiptReturnDto
            {
                Confirm = x.Confirm,
                lstPMIInSHRR = x.productModelStoreHouseReceiptReturns.Select(x => new ResultGetAllPMInStoreHouseReceiptReturnDto
                {
                    ProductModelShowName = x.ProductModelStoreHouseReceipt.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModelStoreHouseReceipt.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModelStoreHouseReceipt.ProductModel.Product.Name + " - " +
                        (x.ProductModelStoreHouseReceipt.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModelStoreHouseReceipt.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModelStoreHouseReceipt.ProductModel.Name.ToLower() != "withoutmodel" ? " " + x.ProductModelStoreHouseReceipt.ProductModel.Name : ""),
                    ProductModelStoreHouseReceiptId = x.ProductModelStoreHouseReceiptId,
                    ReturnCount = x.ReturnCount,
                    AllCount = x.AllCount,
                    InsertDateTime = x.InsertDateTime,
                    ProductDate = x.ProductModelStoreHouseReceipt.ProductionDate,
                    ExpireDate = x.ProductModelStoreHouseReceipt.ExpireDate
                }).ToList()
            }).ToListAsync();

        var qryResult = _context.ProductModelStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == request.StoreHouseReceiptId).Select(x => new ResultGetAllPMInStoreHouseReceiptReturnDto
        {
            ProductModelShowName = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                       x.ProductModel.Product.Name + " - " +
                       (x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                       x.ProductModel.Name.ToLower() != "withoutmodel" ? " " + x.ProductModel.Name : ""),
            ProductModelStoreHouseReceiptId = x.ID,
            ReturnCount = 0,
            RemainCount = x.AllCount,
            AllCount = x.AllCount,
            ProductDate = x.ProductionDate,
            ExpireDate = x.ExpireDate
        });
        List<ResultGetAllPMInStoreHouseReceiptReturnDto> lstPM = await qryResult.ToListAsync();


        //در صورتی که قبلا لیستی برگشت نخورده باشد، کل محصولات داخل فاکتور خرید برگشت داده میشود
        if (result != null)
        {
            if (result.Count != 0)
            {
                List<clsStoreHouseReceiptReturn> lstStoreHouseReceiptReturn = await _context.StoreHouseReceiptReturns.Include(x => x.storeHouseReceipt).Where(x => x.StoreHouseReceiptId == request.StoreHouseReceiptId).ToListAsync();
                List<Guid> lstSHRR = lstStoreHouseReceiptReturn.Select(x => x.ID).ToList();
                List<clsProductModelStoreHouseReceiptReturn> lstPMSSHRR = await _context.ProductModelStoreHouseReceiptReturns.Where(x => lstSHRR.Contains(x.StoreHouseReceiptReturnId)).ToListAsync();

                List<ResultGetAllPMInStoreHouseReceiptReturnDto> lstNewPMInserted = new List<ResultGetAllPMInStoreHouseReceiptReturnDto>();
                foreach (var item in result)
                {
                    foreach (var SHRR in item.lstPMIInSHRR)
                    {
                        long lngBeforeReturnCount = 0;
                        foreach (var _PMSSHRR in lstPMSSHRR)
                        {
                            if (SHRR.ProductModelStoreHouseReceiptId == _PMSSHRR.ProductModelStoreHouseReceiptId)
                            {
                                lngBeforeReturnCount += _PMSSHRR.ReturnCount;
                                //break;
                            }
                        }
                        SHRR.RemainCount = SHRR.AllCount - lngBeforeReturnCount;
                        SHRR.InsertDateTime = SHRR.InsertDateTime;

                        lstNewPMInserted.Add(SHRR);
                    }
                }

                foreach (var item in lstPM)
                {
                    bool blnCheck = false;
                    foreach (var PMInserted in lstNewPMInserted)
                    {
                        if (item.ProductModelStoreHouseReceiptId == PMInserted.ProductModelStoreHouseReceiptId)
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

                return new ResultDto<List<ResultGetAllPMInStoreHouseReceiptReturnDto>>
                {
                    Data = lstNewPMInserted,
                    IsSuccess = true,
                    Message = ConstantKeys.ListMessageCorrectly
                };
            }
            else
            {
                var qryResult1 = _context.ProductModelStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == request.StoreHouseReceiptId).Select(x => new ResultGetAllPMInStoreHouseReceiptReturnDto
                {
                    ProductModelShowName = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                       x.ProductModel.Product.Name + " - " +
                       (x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                       x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                       x.ProductModel.Name.ToLower() != "withoutmodel" ? " " + x.ProductModel.Name : ""),
                    ProductModelStoreHouseReceiptId = x.ID,
                    ReturnCount = 0,
                    RemainCount = x.AllCount,
                    AllCount = x.AllCount,
                    ProductDate = x.ProductionDate,
                    ExpireDate = x.ExpireDate
                });

                List<ResultGetAllPMInStoreHouseReceiptReturnDto> lstPM1 = await qryResult1.ToListAsync();
                return new ResultDto<List<ResultGetAllPMInStoreHouseReceiptReturnDto>>
                {
                    Data = lstPM1,
                    IsSuccess = true,
                    Message = ConstantKeys.ListMessageCorrectly
                };
            }
        }
        else
        {
            var qryResult1 = _context.ProductModelStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == request.StoreHouseReceiptId).Select(x => new ResultGetAllPMInStoreHouseReceiptReturnDto
            {
                ProductModelShowName = x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModel.Product.Name + " - " +
                        (x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        x.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        x.ProductModel.Name.ToLower() != "withoutmodel" ? " " + x.ProductModel.Name : ""),
                ProductModelStoreHouseReceiptId = x.ID,
                ReturnCount = 0,
                RemainCount = x.AllCount,
                AllCount = x.AllCount,
                ProductDate = x.ProductionDate,
                ExpireDate = x.ExpireDate
            });

            List<ResultGetAllPMInStoreHouseReceiptReturnDto> lstPM1 = await qryResult1.ToListAsync();
            return new ResultDto<List<ResultGetAllPMInStoreHouseReceiptReturnDto>>
            {
                Data = lstPM1,
                IsSuccess = true,
                Message = ConstantKeys.ListMessageCorrectly
            };
        }
    }




    //private readonly IDataBaseContext _context = context;
    //public async Task<ResultDto<List<ResultGetAllPMInStoreHouseReceiptReturnDto>>> GetAllPMInStoreHouseReceiptReturn(RequestGetAllPMInStoreHouseReceiptReturnDto request)
    //{
    //    List<ResultGetAllPMInStoreHouseReceiptReturnDto> result = await _context.ProductModelStoreHouseReceiptReturns.Include(x => x.StoreHouseReceiptReturn).Where(x => x.StoreHouseReceiptReturn.StoreHouseReceiptId == request.StoreHouseReceiptId)
    //        .Select(x => new ResultGetAllPMInStoreHouseReceiptReturnDto
    //        {
    //            ProductModelStoreHouseReceiptId = x.ProductModelStoreHouseReceiptId,
    //            ReturnCount = x.ReturnCount,
    //        }).ToListAsync();
    //    if (result.Count != 0)
    //    {
    //        return new ResultDto<List<ResultGetAllPMInStoreHouseReceiptReturnDto>>
    //        {
    //            Data = result,
    //            IsSuccess = true,
    //            Message = ConstantKeys.ListMessageCorrectly
    //        };
    //    }
    //    else
    //    {

    //    }
    //}
}