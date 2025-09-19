using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelStoreHouse.Commands.DeleteMaxMinOrderPointForSH;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Domain.Entities.Product;

namespace Accounting.Application.Services.ProductSection.ProductModelStoreHouse.Commands.DeleteMaxMinOrderPointForSH;

public class DeleteMaxMinOrderPointForSHService : IDeleteMaxMinOrderPointForSHService
{
    private IDataBaseContext _context;

    public DeleteMaxMinOrderPointForSHService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto DeleteMaxMinOrderPointForSH(RequestDeleteMaxMinOrderPointForSHDto request, ResultGetTokenDto resultGetTokenDto)
    {
        Guid gCurrentUserId = Guid.Parse(resultGetTokenDto.UserId);
        clsProductModelStorehouseMaxMinAndOrderPoint currentProductModelStorehouseMaxMinAndOrderPoint =
            _context.ProductModelStorehouseMaxMinAndOrderPoints.FirstOrDefault(x => x.ID == request.ProductModelStorehouseId);
        if (currentProductModelStorehouseMaxMinAndOrderPoint != null)
        {
            currentProductModelStorehouseMaxMinAndOrderPoint.IsDeleted = true;
            currentProductModelStorehouseMaxMinAndOrderPoint.RemoveDateTime = DateTime.Now;
            currentProductModelStorehouseMaxMinAndOrderPoint.DeleterId = gCurrentUserId;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "Delete was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "No record found"
            };
        }
    }
}
