using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Accounting.Domain.Entities.Commons;

namespace Accounting.Persistence.Context;
public static class EntityFrameworkHelpers
{
    /// <summary>
    /// Global filter to avoid reading deleted items
    /// </summary>
    /// <param name="modelBuilder"></param>
    public static void SetGlobalFilterForIsDeleted(this ModelBuilder modelBuilder)
    {
        Expression<Func<clsBaseEntity, bool>> filterExpr1 = bm => !bm.IsDeleted;
        Expression<Func<CustomBaseEntity, bool>> filterExpr2 = bm => !bm.IsDeleted;

        var entitiesToApplyGlobalFilter = modelBuilder.Model.GetEntityTypes()
            .Where(x => x.ClrType.IsAssignableTo(typeof(clsBaseEntity)) ||
                        x.ClrType.IsAssignableTo(typeof(CustomBaseEntity))).ToList();
        foreach (var mutableEntityType in entitiesToApplyGlobalFilter)
        {
            var parameter = Expression.Parameter(mutableEntityType.ClrType);
            Expression body;
            if (mutableEntityType.ClrType.IsAssignableTo(typeof(clsBaseEntity)))
            {
                body = ReplacingExpressionVisitor.Replace(filterExpr1.Parameters.First(), parameter, filterExpr1.Body);
            }
            else
            {
                body = ReplacingExpressionVisitor.Replace(filterExpr2.Parameters.First(), parameter, filterExpr2.Body);
            }
            var lambdaExpression = Expression.Lambda(body, parameter);
            mutableEntityType.SetQueryFilter(lambdaExpression);
        }
    }
}