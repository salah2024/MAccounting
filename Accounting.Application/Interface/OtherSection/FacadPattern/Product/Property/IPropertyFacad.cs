using Accounting.Application.Interface.ProductSection.Property.Commands.DeleteProperty;
using Accounting.Application.Interface.ProductSection.Property.Commands.InsertNewProperty;
using Accounting.Application.Interface.ProductSection.Property.Commands.UpdateProperty;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetAllPropertyForCombo;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetAllPropertyWithSubProperties;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetAllSubPropertyForAutoCompleteInProperty;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetAllSubPropertyForProperty;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetPropertyForDetails;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetPropertyWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Product.Property;

public interface IPropertyFacad
{
    IInsertNewPropertyService insertNewPropertyService { get; }
    IDeletePropertyService deletePropertyService { get; }
    IUpdatePropertyService updatePropertyService { get; }
    IGetAllPropertyForComboService getAllPropertyForComboService { get; }
    IGetAllPropertyWithSubPropertiesService getAllPropertyWithSubPropertiesService { get; }
    IGetPropertyForDetailsService getPropertyForDetailsService { get; }
    IGetPropertyWithIdService getPropertyWithIdService { get; }
    IGetAllSubPropertyForAutoCompleteInPropertyService getAllSubPropertyForAutoCompleteInPropertyService { get; }
    IGetAllSubPropertyForPropertyService getAllSubPropertyForPropertyService { get; }
}