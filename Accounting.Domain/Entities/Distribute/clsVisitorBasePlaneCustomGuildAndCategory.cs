using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Guilds;
using Accounting.Domain.Entities.Product;

namespace Accounting.Domain.Entities.Distribute;

/// <summary>
/// این موجودیت روی تمامی مسیر ها اعمال میشود
/// در یک برنامه ویزیتور، فقط بتواند محصولات یک دسته بندی خاص یا یک صنف خاص و یا ترکیب هر دو را بفروشد
/// یک صنف خاص یا یک دسته خاص یا ترکیب هر دو
/// زمان شروع و پایان باید در بین بازه زمانی سال مالی جاری باشد
/// </summary>
[Table("tblVisitorBasePlaneCustomGuildsAndCategories")]
public class clsVisitorBasePlaneCustomGuildAndCategory : clsBaseEntity
{
    #region Properties

    public Guid VisitorBasePlanId { get; set; }

    public Guid? GuildId { get; set; }

    public Guid? CategoryId { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public bool IsActive { get; set; }

    #endregion

    #region Relations

    public clsVisitorBasePlan VisitorBasePlan { get; set; }

    public clsGuild Guild { get; set; }

    public clsCategory Category { get; set; }

    #endregion
}