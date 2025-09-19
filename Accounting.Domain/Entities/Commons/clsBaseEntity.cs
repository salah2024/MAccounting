using System.ComponentModel.DataAnnotations;

namespace Accounting.Domain.Entities.Commons;

public abstract class clsBaseEntity<TKey>
{
    [Key]
    public TKey ID { get; set; }
    public DateTime InsertDateTime { get; set; } = DateTime.Now;
    public bool IsDeleted { get; set; }
    public DateTime? UpdateDateTime { get; set; }
    public DateTime? RemoveDateTime { get; set; }
    public Guid? CreatorId { get; set; }
    public Guid? UpdaterId { get; set; }
    public Guid? DeleterId { get; set; }
}

public abstract class clsBaseEntity : clsBaseEntity<Guid>
{
    protected clsBaseEntity()
    {
        ID = Guid.NewGuid();
    }
}

/// <summary>
/// برای جداولی که رکورد هایش فقط حذف میشوند و قابلیت به روز رسانی ندارند و فقط بازیابی میشوند
/// </summary>
public abstract class CustomBaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? CreatorId { get; set; }
    public DateTime InsertDateTime { get; set; }
    public DateTime? RemoveDateTime { get; set; }
    public bool IsDeleted { get; set; }
    public Guid? DeleterId { get; set; }
    public DateTime? RestoreDateTime { get; set; }
    public Guid? RestoreByUserId { get; set; }
}

/// <summary>
/// برای جداولی که رکورد هایش فقط حذف میشوند و قابلیت به روز رسانی ندارند
/// </summary>
public abstract class CustomBaseEntity2
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? CreatorId { get; set; }
    public DateTime InsertDateTime { get; set; }
    public DateTime? RemoveDateTime { get; set; }
    public bool IsDeleted { get; set; }
    public Guid? DeleterId { get; set; }
}

/// <summary>
/// موجودیت پایه برای موجودیت هایی که سابقه تغییرات را ثبت میکنند
/// </summary>
public class  HistoryBaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? CreatorId { get; set; }
    public DateTime InsertDateTime { get; set; } = DateTime.Now;
}