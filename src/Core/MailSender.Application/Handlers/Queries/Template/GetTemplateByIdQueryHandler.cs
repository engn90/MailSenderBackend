using AutoMapper;
using MailSender.Application.Handlers.Queries.Template.RequestModel;
using MailSender.Application.Handlers.Queries.Template.ViewModel;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Models.Common;
using MediatR;

namespace MailSender.Application.Handlers.Queries.Template
{
    public class GetTemplateByIdQueryHandler : IRequestHandler<GetTemplateByIdRequest, ApplicationResult<GetTemplateByIdVM>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetTemplateByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<ApplicationResult<GetTemplateByIdVM>> Handle(GetTemplateByIdRequest request, CancellationToken cancellationToken)
        {
            var templateRepo = _unitOfWork.GetRepositoryAsync<Domain.Entities.MailSender.Template>();
            var entity = await templateRepo.GetByIdAsync(request.Id,cancellationToken);
            if (entity == null)
                return ApplicationResult<GetTemplateByIdVM>.NotFound();

            var templateDto = _mapper.Map<Domain.Entities.MailSender.Template>(entity);
            var viewModel = new GetTemplateByIdVM()
            {
                Id = templateDto.Id,
                Name = templateDto.Name,
                Content = templateDto.Content,
                TemplateTypeId = templateDto.TemplateTypeId
            };

            return ApplicationResult<GetTemplateByIdVM>.Success(viewModel);
        }
    }
}
