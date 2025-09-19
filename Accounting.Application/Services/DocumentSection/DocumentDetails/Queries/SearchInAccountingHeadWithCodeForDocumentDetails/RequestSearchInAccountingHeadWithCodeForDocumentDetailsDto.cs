using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.SearchInAccountingHeadWithCodeForDocumentDetails;



public class RequestSearchInAccountingHeadWithCodeForDocumentDetailsDto
{
    [RegularExpression("^[0-9]*$", ErrorMessage = "The code entered is not valid")]
    public string Code { get; set; }
}