using Accounting.Domain.Entities.Guilds;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblCategoriesGuilds")]
public class clsCategoryGuild
{
    #region Properties

    public DateTime InsertDateTime { get; set; }

    public Guid? CreatorId { get; set; }

    public Guid CategoryId { get; set; }

    public Guid GuildId { get; set; }

    #endregion

    #region Relations

    public clsGuild Guild { get; set; }

    public clsCategory Category { get; set; }

    #endregion
}
