using AutoMapper;
using MailSender.Application.Handlers.Commands.Attribute.RequestModels;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Interfaces.Logging;
using MailSender.Application.Interfaces.MessageBroker;
using MailSender.Application.Interfaces.Schedule;
using MailSender.Application.MessageBroker;
using MailSender.Application.Models.Common;
using MediatR;

namespace MailSender.Application.Handlers.Commands.Attribute
{
    public class AddAttributeCommandHandler : IRequestHandler<AddAttributeCommandRequest, ApplicationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAppLogger<AddAttributeCommandHandler> _logger;
        private readonly ISchedule _schedule;
        private readonly IEventBus _bus;
        private readonly OutboxProcessor _outboxProcessor;
        public AddAttributeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IAppLogger<AddAttributeCommandHandler> logger, ISchedule schedule, IEventBus bus, OutboxProcessor outboxProcessor)
            => (_unitOfWork, _mapper, _logger, _schedule, _bus, _outboxProcessor)
            = (unitOfWork, mapper, logger, schedule, bus, outboxProcessor);

        public async Task<ApplicationResult<int>> Handle(AddAttributeCommandRequest request, CancellationToken cancellationToken)
        {
            var attrRepo = _unitOfWork.GetRepositoryAsync<Domain.Entities.MailSender.Attribute>();

            var exsistEntity = await attrRepo.SingleAsync(x => x.Name == request.Name);
            if (exsistEntity != null)
                return ApplicationResult<int>.Fail("This attribue already created before");

            var attrEntity = new Domain.Entities.MailSender.Attribute
            {
                Name = request.Name,
                IsRequired = request.IsRequired
            };


            var addedEntity = await attrRepo.AddAsync(attrEntity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ApplicationResult<int>.Success(addedEntity.Id);
        }
    }
}
