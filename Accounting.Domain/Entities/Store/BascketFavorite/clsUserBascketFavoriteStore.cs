using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Store.BascketFavorite;

[Table("tblUserBascketFavoriteStore")]
public class clsUserBascketFavoriteStore:clsBaseEntity
{
    [ForeignKey("UserInfo")]
    public Guid UserInfoId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    public string Code { get; set; }
    /// <summary>
    /// 1-UserBascket
    /// 2-UserFavorite
    /// </summary>
    public int Type { get; set; }
    public bool Confirm { get; set; }

    public virtual ICollection<clsBascketFavoriteStoreProductModels> BascketFavoriteStoreProductModels { get; set; }
}