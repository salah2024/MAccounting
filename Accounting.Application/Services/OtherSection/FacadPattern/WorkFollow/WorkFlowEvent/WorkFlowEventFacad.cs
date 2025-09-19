using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.WorkFollow.WorkFlowEvent;
using Accounting.Application.Interface.WorkFollowSection.WorkFlowEvent.Commands.WorkFlowEventConfirmReject;
using Accounting.Application.Interface.WorkFollowSection.WorkFollowEvent.Commands.WorkFlowEventWithOutIdea;
using Accounting.Application.Services.WorkFollowSection.WorkFollowEvent.Commands.WorkFlowEventWithOutIdea;
using Accounting.Application.Services.WorkFollowSection.WorkFlowEvent.Commands.WorkFlowConfirmReject;
using Microsoft.AspNetCore.Http;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.WorkFollowSection.WorkFlowEvent.Queries.GetAllWorkFlowEventWithUserId;
using Accounting.Application.Services.WorkFollowSection.WorkFollowEvent.Queries.GetAllWorkFlowEventWithUserId;
using AutoMapper;

namespace Accounting.Application.Services.OtherSection.FacadPattern.WorkFlow.WorkFlowEvent;

public class WorkFlowEventFacad(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService, IMapper mapper) : IWorkFlowEventFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly IMapper _mapper = mapper;

    private IGetAllWorkFlowEventWithUserIdService _getAllWorkFlowEventWithUserIdService;
    public IGetAllWorkFlowEventWithUserIdService getAllWorkFlowEventWithUserIdService
    {
        get
        {
            return _getAllWorkFlowEventWithUserIdService = _getAllWorkFlowEventWithUserIdService ?? new GetAllWorkFlowEventWithUserIdService(_context, _httpContextAccessor);
        }
    }
    private IWorkFlowEventWithOutIdeaService _workFlowEventWithOutIdeaService;
    public IWorkFlowEventWithOutIdeaService workFlowEventWithOutIdeaService
    {
        get
        {
            return _workFlowEventWithOutIdeaService = _workFlowEventWithOutIdeaService ?? new WorkFlowEventWithOutIdeaService(_context);
        }
    }
    private IWorkFlowEventConfirmRejectService _workFlowEventConfirmRejectService;
    public IWorkFlowEventConfirmRejectService workFlowEventConfirmRejectService
    {
        get
        {
            return _workFlowEventConfirmRejectService = _workFlowEventConfirmRejectService ?? new WorkFlowEventConfirmRejectService(_context, _httpContextAccessor, _dateTimeService, _mapper);
        }
    }
}