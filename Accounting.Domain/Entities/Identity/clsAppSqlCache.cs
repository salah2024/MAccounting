using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Domain.Entities.Identity;

/// <summary>
/// For Microsoft.Extensions.Caching.SqlServer
/// More info: http://www.dntips.ir/post/2577
/// and http://www.dntips.ir/post/2578
/// plus http://www.dntips.ir/post/2581
/// </summary>
[Table("AppSqlCache")]
[Index(nameof(ExpiresAtTime), Name = "Index_ExpiresAtTime")]
public class clsAppSqlCache
{
    [MaxLength(449)]
    public string Id { get; set; }

    [Required]
    public byte[] Value { get; set; } = null!;

    public DateTimeOffset ExpiresAtTime { get; set; }

    public long? SlidingExpirationInSeconds { get; set; }

    public DateTimeOffset? AbsoluteExpiration { get; set; }
}