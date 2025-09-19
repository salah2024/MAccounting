using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoId
{
    public class ResultGetAllMediaWithCustomerPlaceInfoIdDto
    {
        public Guid Id { get; set; }
        public Guid CustomerPlaceInfoId { get; set; }
        public Guid MediaTypeId { get; set; }
        public string? FileName { get; set; }
        public string? Extension { get; set; }
        public string? DownloadUrl { get; set; }
        public string? LocalPath { get; set; }
        public string? InsertDate { get; set; }
        public string? UpdateTime { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
