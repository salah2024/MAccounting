using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.AuditableEntity;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Accounting.Application.AuditableEntity;

public static class AuditableShadowProperties
{
    public static readonly string CreatedByBrowserName = nameof(CreatedByBrowserName);

    public static readonly string ModifiedByBrowserName = nameof(ModifiedByBrowserName);

    public static readonly string CreatedByIp = nameof(CreatedByIp);

    public static readonly string ModifiedByIp = nameof(ModifiedByIp);

    public static readonly string CreatorId = nameof(CreatorId);

    public static readonly string UpdaterId = nameof(UpdaterId);

    public static readonly string InsertDateTime = nameof(InsertDateTime);

    public static readonly string UpdateDateTime = nameof(UpdateDateTime);

    public static void AddAuditableShadowProperties(this ModelBuilder modelBuilder)
    {
        if (modelBuilder == null)
        {
            throw new ArgumentNullException(nameof(modelBuilder));
        }

        foreach (var clrType in modelBuilder.Model
                     .GetEntityTypes()
                     .Where(e => typeof(IAuditableEntity).IsAssignableFrom(e.ClrType))
                     .Select(e => e.ClrType))
        {
            modelBuilder.Entity(clrType)
                .Property<string>(CreatedByBrowserName).HasMaxLength(1000);
            modelBuilder.Entity(clrType)
                .Property<string>(ModifiedByBrowserName).HasMaxLength(1000);

            modelBuilder.Entity(clrType)
                .Property<string>(CreatedByIp).HasMaxLength(255);
            modelBuilder.Entity(clrType)
                .Property<string>(ModifiedByIp).HasMaxLength(255);

            modelBuilder.Entity(clrType)
                .Property<Guid?>(CreatorId);
            modelBuilder.Entity(clrType)
                .Property<Guid?>(UpdaterId);

            modelBuilder.Entity(clrType)
                .Property<DateTime>(InsertDateTime);
            modelBuilder.Entity(clrType)
                .Property<DateTime?>(UpdateDateTime);
        }
    }

    /// <summary>
    /// More info: http://www.dntips.ir/post/2507
    /// </summary>
    public static void SetAuditableEntityPropertyValues(
        this ChangeTracker changeTracker,
        AppShadowProperties props)
    {
        if (changeTracker == null)
        {
            throw new ArgumentNullException(nameof(changeTracker));
        }

        if (props == null)
        {
            return;
        }

        var modifiedEntries = changeTracker.Entries<IAuditableEntity>()
            .Where(x => x.State == EntityState.Modified);
        foreach (var modifiedEntry in modifiedEntries)
        {
            modifiedEntry.SetModifiedShadowProperties(props);
        }

        var addedEntries = changeTracker.Entries<IAuditableEntity>()
            .Where(x => x.State == EntityState.Added);
        foreach (var addedEntry in addedEntries)
        {
            addedEntry.SetAddedShadowProperties(props);
        }
    }

    public static void SetAddedShadowProperties(this EntityEntry<IAuditableEntity> addedEntry,
        AppShadowProperties props)
    {
        if (addedEntry == null)
        {
            throw new ArgumentNullException(nameof(addedEntry));
        }

        if (props == null)
        {
            return;
        }

        addedEntry.Property(InsertDateTime).CurrentValue = props.Now;
        if (!string.IsNullOrWhiteSpace(props.UserAgent))
        {
            addedEntry.Property(CreatedByBrowserName).CurrentValue = props.UserAgent;
        }

        if (!string.IsNullOrWhiteSpace(props.UserIp))
        {
            addedEntry.Property(CreatedByIp).CurrentValue = props.UserIp;
        }

        if (props.UserId.HasValue)
        {
            addedEntry.Property(CreatorId).CurrentValue = props.UserId;
        }
    }

    public static void SetModifiedShadowProperties(this EntityEntry<IAuditableEntity> modifiedEntry,
        AppShadowProperties props)
    {
        if (modifiedEntry == null)
        {
            throw new ArgumentNullException(nameof(modifiedEntry));
        }

        if (props == null)
        {
            return;
        }

        modifiedEntry.Property(UpdateDateTime).CurrentValue = props.Now;
        if (!string.IsNullOrWhiteSpace(props.UserAgent))
        {
            modifiedEntry.Property(ModifiedByBrowserName).CurrentValue = props.UserAgent;
        }

        if (!string.IsNullOrWhiteSpace(props.UserIp))
        {
            modifiedEntry.Property(ModifiedByIp).CurrentValue = props.UserIp;
        }

        if (props.UserId.HasValue)
        {
            modifiedEntry.Property(UpdaterId).CurrentValue = props.UserId;
        }
    }

    public static AppShadowProperties GetShadowProperties(this IHttpContextAccessor httpContextAccessor)
    {
        if (httpContextAccessor == null)
        {
            return null;
        }

        var httpContext = httpContextAccessor.HttpContext;
        return new AppShadowProperties
        {
            UserAgent = httpContext?.Request?.Headers["User-Agent"].ToString(),
            UserIp = httpContext?.Connection?.RemoteIpAddress?.ToString(),
            Now = DateTime.Now,
            UserId = GetUserId(httpContext)
        };
    }

    private static Guid? GetUserId(HttpContext httpContext)
    {
        return httpContext?.User?.Identity?.GetUserId();
    }
}