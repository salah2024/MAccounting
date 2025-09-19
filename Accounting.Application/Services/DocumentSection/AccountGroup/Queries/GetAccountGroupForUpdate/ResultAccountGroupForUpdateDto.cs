using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAccountGroupForUpdate
{
    public class ResultAccountGroupForUpdateDto
    {
        public Guid AccountGroupId { get; set; }
        public Guid NatureId { get; set; }
        public string NatureName { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Color { get; set; }
        public string TypeText { get; set; }
        public string Description { get; set; }
    }
}
