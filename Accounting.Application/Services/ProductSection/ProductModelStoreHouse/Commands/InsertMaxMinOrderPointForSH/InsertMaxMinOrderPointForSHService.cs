using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.InsertMaxMinOrderPointForSH;
using Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Forms.InsertMaxMinOrderPointForSH;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Domain.Entities.Product;

namespace Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Commands.InsertMaxMinOrderPointForSH;

public class InsertMaxMinOrderPointForSHService : IInsertMaxMinOrderPointForSHService
{
    private IDataBaseContext _context;

    public InsertMaxMinOrderPointForSHService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto InsertMaxMinOrderPointForSH(InsertMaxMinOrderPointForSHFrm reqFrm, ResultGetTokenDto resultGetTokenDto)
    {
        Guid gCurrentUserId = Guid.Parse(resultGetTokenDto.UserId);

        clsProductModelStorehouseMaxMinAndOrderPoint currentMaxMinOrderPoint = _context.ProductModelStorehouseMaxMinAndOrderPoints
        .FirstOrDefault(x => x.ProductModelStorehouseId == reqFrm.ProductModelStorehouseId);
        if (currentMaxMinOrderPoint != null)
        {
            bool blnCheck = false;
            if (currentMaxMinOrderPoint.MaxValue != reqFrm.MaxValue ||
                currentMaxMinOrderPoint.MinValue != reqFrm.MinValue ||
                currentMaxMinOrderPoint.OrderPointValue != reqFrm.OrderPointValue)
            {
                currentMaxMinOrderPoint.IsActive = false;
                currentMaxMinOrderPoint.ToDate = DateTime.Now;
                currentMaxMinOrderPoint.UpdaterId = gCurrentUserId;
                blnCheck = true;
            }

            if (blnCheck)
            {
                clsProductModelStorehouseMaxMinAndOrderPoint productModelStorehouseMaxMinAndOrderPoint =
                    new clsProductModelStorehouseMaxMinAndOrderPoint
                    {
                        ProductModelStorehouseId = reqFrm.ProductModelStorehouseId,
                        MaxValue = reqFrm.MaxValue,
                        MinValue = reqFrm.MinValue,
                        OrderPointValue = reqFrm.OrderPointValue,
                        FromDate = DateTime.Now,
                        ToDate = null,
                        IsActive = true,
                        CreatorId = gCurrentUserId,
                        UnitId = reqFrm.UnitId
                    };
                _context.ProductModelStorehouseMaxMinAndOrderPoints.Add(productModelStorehouseMaxMinAndOrderPoint);
            }
        }
        else
        {
            clsProductModelStorehouseMaxMinAndOrderPoint productModelStorehouseMaxMinAndOrderPoint =
                    new clsProductModelStorehouseMaxMinAndOrderPoint
                    {
                        ProductModelStorehouseId = reqFrm.ProductModelStorehouseId,
                        MaxValue = reqFrm.MaxValue,
                        MinValue = reqFrm.MinValue,
                        OrderPointValue = reqFrm.OrderPointValue,
                        FromDate = DateTime.Now,
                        ToDate = null,
                        IsActive = true,
                        CreatorId = gCurrentUserId,
                        UnitId = reqFrm.UnitId
                    };
            _context.ProductModelStorehouseMaxMinAndOrderPoints.Add(productModelStorehouseMaxMinAndOrderPoint);
        }
        _context.SaveChanges();
        return new ResultDto
        {
            IsSuccess = true,
            Message = "insert was done correctly",
        };
    }
}
