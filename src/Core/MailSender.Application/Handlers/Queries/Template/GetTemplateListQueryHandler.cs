using AutoMapper;
using MailSender.Application.Handlers.Queries.Template.Dto;
using MailSender.Application.Handlers.Queries.Template.RequestModel;
using MailSender.Application.Handlers.Queries.Template.ViewModel;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Models.Common;
using MediatR;

namespace MailSender.Application.Handlers.Queries.Template
{
    public class GetTemplateListQueryHandler : IRequestHandler<GetTemplateListRequest, ApplicationResult<GetTemplateListVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetTemplateListQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<ApplicationResult<GetTemplateListVM>> Handle(GetTemplateListRequest request, CancellationToken cancellationToken)
        {
            var templateRepo = _unitOfWork.GetRepositoryAsync<Domain.Entities.MailSender.Template>();
            var result = await templateRepo.GetAllAsync(x => x.OrderByDescending(y => y.Id), includes: (x => x.TemplateType), cancellationToken: cancellationToken);
            if (result == null)
                return ApplicationResult<GetTemplateListVM>.NotFound();

            var viewModel = new GetTemplateListVM()
            {
                TemplateList = _mapper.Map<IList<Domain.Entities.MailSender.Template>, IList<TemplateDto>>(result),
                Count = result.Count
            };

            return ApplicationResult<GetTemplateListVM>.Success(viewModel);
        }
    }
}
