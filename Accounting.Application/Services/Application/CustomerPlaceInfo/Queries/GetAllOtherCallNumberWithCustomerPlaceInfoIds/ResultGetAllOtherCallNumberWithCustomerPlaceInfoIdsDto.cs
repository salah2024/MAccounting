using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoIds
{
    public class ResultGetAllOtherCallNumberWithCustomerPlaceInfoIdsDto
    {
        public Guid? CustomerPlaceInfoId { get; set; }
        public Guid OtherCallNumberId { get; set; }
        public Guid? PostId { get; set; }
        public string FullName { get; set; }
        public string MobileNumber { get; set; }
        public string InsertDate { get; set; }
        public string UpdateTime { get; set; }
        public bool IsDeleted { get; set; }
    }
}
