using AutoMapper;

namespace Accounting.Application.Mappings.Common;

public class TrimAllStringProperty : IMappingAction<object, object>
{
    public void Process(object source, object destination, ResolutionContext context)
    {
        var stringProperties = destination.GetType()
            .GetProperties()
            .Where(p => p.PropertyType == typeof(string));

        foreach (var stringProperty in stringProperties)
        {
            var currentValue = (string?)stringProperty.GetValue(destination);
            if (currentValue != null)
                stringProperty.SetValue(destination, currentValue.Trim(), null);
        }
    }
}
