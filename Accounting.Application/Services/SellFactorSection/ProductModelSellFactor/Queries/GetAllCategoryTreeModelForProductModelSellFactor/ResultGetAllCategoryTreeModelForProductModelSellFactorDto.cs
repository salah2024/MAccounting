using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllCategoryTreeModelForProductModelSellFactor
{
    public class ResultGetAllCategoryTreeModelForProductModelSellFactorDto
    {
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
        public bool IsActive { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
    }
}
