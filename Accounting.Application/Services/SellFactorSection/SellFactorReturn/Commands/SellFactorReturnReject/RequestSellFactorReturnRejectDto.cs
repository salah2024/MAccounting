using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnReject;

public class RequestSellFactorReturnRejectDto
{
    public Guid SellFactorReturnId { get; set; }
    public string Description { get; set; }
}
