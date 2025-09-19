namespace RacoSoft.Common.Collections;

/// <summary>
/// Collections Extensions
/// </summary>
public static class CollectionsExtensions
{
    /// <summary>
    /// Adds the `AddRange` to an `IList`
    /// </summary>
    public static void AddRange<T>(this IList<T> source, IEnumerable<T> newList)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(newList);

        if (source is List<T> concreteList)
        {
            concreteList.AddRange(newList);
            return;
        }

        foreach (var element in newList)
        {
            source.Add(element);
        }
    }
}