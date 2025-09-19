using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Services.Application.ProductSection.ProductModel.Queries.GetProductModels;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.ProductSection.ProductModel.Queries.GetProductModels;

public interface IGetProductModelsService
{
    /// <summary>
    /// خواندن مدل محصولات
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<ResultDto<ResultGetProductModelsAndOtherDataForPageDto>> ExecuteAsync(RequestGetProductModelsDto request);
}
