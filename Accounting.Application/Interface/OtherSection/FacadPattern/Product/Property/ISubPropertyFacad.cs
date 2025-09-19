using Accounting.Application.Interface.ProductSection.SubProperty.Commands.DeleteSubProperty;
using Accounting.Application.Interface.ProductSection.SubProperty.Commands.InsertNewSubProperty;
using Accounting.Application.Interface.ProductSection.SubProperty.Commands.UpdateSubProperty;
using Accounting.Application.Interface.ProductSection.SubProperty.Queries.GetAllSubProperty;
using Accounting.Application.Interface.ProductSection.SubProperty.Queries.GetAllSubPropertyForCombo;
using Accounting.Application.Interface.ProductSection.SubProperty.Queries.GetSubPropertyForDetails;
using Accounting.Application.Interface.ProductSection.SubProperty.Queries.GetSubPropertyWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Product.Property;

public interface ISubPropertyFacad
{
    IInsertNewSubPropertyService insertNewSubPropertyService { get; }
    IUpdateSubPropertyService updateSubPropertyService { get; }
    IDeleteSubPropertyService deleteSubPropertyService { get; }
    IGetAllSubPropertyForComboService getAllSubPropertyForComboService { get; }
    IGetSubPropertyForDetailsService getSubPropertyForDetailsService { get; }
    IGetSubPropertyWithIdService getSubPropertyWithIdService { get; }
    IGetAllSubPropertyService getAllSubPropertyService { get; }
}