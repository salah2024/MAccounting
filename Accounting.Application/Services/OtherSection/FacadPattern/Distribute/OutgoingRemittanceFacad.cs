using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DistributeSection.OutgoingRemittance.Commands.InsertOutgoingRemittance;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Distribute;
using Accounting.Application.Services.DistributeSection.OutgoingRemittance.Commands.InsertOutgoingRemittance;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Distribute;

public class OutgoingRemittanceFacad(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IDateTimeService dateTimeService) : IOutgoingRemittanceFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;

    private IInsertOutgoingRemittanceService? _insertOutgoingRemittanceService;
    public IInsertOutgoingRemittanceService InsertOutgoingRemittanceService => _insertOutgoingRemittanceService ??= new InsertOutgoingRemittanceService(context, _httpContextAccessor, _dateTimeService);
}