using AutoMapper;
using MailSender.Application.Exceptions;
using MailSender.Application.Handlers.Queries.Attribute.Dto;
using MailSender.Application.Handlers.Queries.Attribute.RequestModels;
using MailSender.Application.Handlers.Queries.Attribute.ViewModels;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Interfaces.DataAccess.NoSql;
using MailSender.Application.Models.Common;
using MediatR;

namespace MailSender.Application.Handlers.Queries.Attribute
{
    public class GetAttributeListQueryHandler : IRequestHandler<GetAttributeListRequest, ApplicationResult<GetAttributeListVm>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly INoSqlRepository _noSqlRepository;
        public GetAttributeListQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, INoSqlRepository noSqlRepository)
            => (_unitOfWork, _mapper, _noSqlRepository) = (unitOfWork, mapper, noSqlRepository);

        public async Task<ApplicationResult<GetAttributeListVm>> Handle(GetAttributeListRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var attrRepo = _unitOfWork.GetRepositoryAsync<Domain.Entities.MailSender.Attribute>();
                var resultData = await attrRepo.GetAllAsync(x => x.OrderByDescending(y => y.Id), cancellationToken: cancellationToken);
                if (resultData == null)
                    return ApplicationResult<GetAttributeListVm>.NotFound();

                var viewModel = new GetAttributeListVm()
                {
                    AttributeList = _mapper.Map<IList<Domain.Entities.MailSender.Attribute>, IList<AttributeDto>>(resultData),
                    Count = resultData.Count
                };
                return ApplicationResult<GetAttributeListVm>.Success(viewModel);

            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ExceptionHandler.GetResult<GetAttributeListVm>(ex);
            }
        }
    }
}
