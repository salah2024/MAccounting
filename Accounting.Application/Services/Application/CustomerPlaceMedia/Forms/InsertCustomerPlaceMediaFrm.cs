using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.Application.CustomerPlaceMedia.Forms;

public class InsertCustomerPlaceMediaFrm
{
    public Guid id { get; set; }
    public Guid customerPlaceInfoId { get; set; }
    public Guid mediaTypeId { get; set; }
    public IFormFile? file { get; set; }
    public string? fileName { get; set; }
    public string? extension { get; set; }
    public string? downloadUrl { get; set; }
    public string? localPath { get; set; }
    public string? insertDate { get; set; }
    public string? updateTime { get; set; }
    public string? isDeleted { get; set; }
    
}

