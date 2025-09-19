using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;

namespace Accounting.Domain.Entities.UserManager;

[Table("VisitorRoutes")]
public class clsVisitorRoute : HistoryBaseEntity
{
    #region Properties

    public string RouteTitle { get; set; }

    public Guid RouteId { get; set; }

    public Guid? ParentId { get; set; }

    #endregion

    #region Relations

    public clsVisitorRoute Parent { get; set; }

    public ICollection<clsVisitorRoute> VisitorRoutes { get; set; }

    #endregion
}