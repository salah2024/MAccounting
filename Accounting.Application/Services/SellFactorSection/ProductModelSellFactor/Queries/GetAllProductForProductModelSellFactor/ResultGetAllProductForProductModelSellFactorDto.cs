using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductForProductModelSellFactor
{
    public class ResultGetAllProductForProductModelSellFactorDto
    {
        public Guid ProductId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string NickName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime InsertDateTime { get; set; }
    }
}
