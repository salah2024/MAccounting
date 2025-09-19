using Accounting.Application.Services.Store.BascketFavorite.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.BascketFavorite.Commands.InsertNewUserBascketFavorite;

public interface IInsertNewUserBascketService
{
    ResultDto InsertNewUserBascket(InsertNewBascketFrm request);
}