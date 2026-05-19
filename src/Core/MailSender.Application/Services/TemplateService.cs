using MailSender.Application.Handlers.Commands.Template.RequestModel;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Interfaces.Services;
using MailSender.Application.Models.Common;
using MailSender.Domain.Entities.MailSender;

namespace MailSender.Application.Services
{
    public class TemplateService: ITemplateService
    {
        private readonly IUnitOfWork _unitOfWork;
        public TemplateService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApplicationResult<Empty>> AddTemplateAsync(SaveTemplateCommandRequest request, CancellationToken cancellationToken)
        {
            var templateRepo = _unitOfWork.GetRepositoryAsync<Domain.Entities.MailSender.Template>();
            var templateAttrRepo = _unitOfWork.GetRepositoryAsync<Domain.Entities.MailSender.TemplateAttribute>();
            try
            {
                await _unitOfWork.StartTransaction(cancellationToken);

                #region Add Template
                var newTemplate = new Domain.Entities.MailSender.Template()
                {
                    Name = request.Name,
                    Content = request.Content,
                    TemplateTypeId = request.TemplateTypeId
                };
                var addedEntity = await templateRepo.AddAsync(newTemplate, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                #endregion

                #region Add Template Attributes
                if (request.AttributeIdList != null && request.AttributeIdList.Count > 0)
                {
                    List<TemplateAttribute> templateAttributes = request.AttributeIdList.Select(x => new TemplateAttribute()
                    {
                        AttributeId = x,
                        TemplateId = newTemplate.Id
                    }).ToList();
                    await templateAttrRepo.AddAsync(templateAttributes, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }
                #endregion

                await _unitOfWork.CloseTransaction(cancellationToken);
                return ApplicationResult<Empty>.Success();
            }
            catch
            {
                await _unitOfWork.RollbackTransaction(cancellationToken);
                return ApplicationResult<Empty>.Fail();
            }
        }
        public async Task<ApplicationResult<Empty>> UpdateTemplateAsync(SaveTemplateCommandRequest request, CancellationToken cancellationToken)
        {
            if(request.Id == 0)
                return ApplicationResult<Empty>.Fail(); 

            var templateRepo = _unitOfWork.GetRepositoryAsync<Template>();
            var templateAttrRepo = _unitOfWork.GetRepositoryAsync<Domain.Entities.MailSender.TemplateAttribute>();

            var templateEntity = await templateRepo.SingleAsync(x => x.Id == request.Id, disableTracking: false, cancellationToken: cancellationToken);
            if (templateEntity == null)
                return ApplicationResult<Empty>.Fail($"Could not be found entity.Template Id :{request.Id}");

            try
            {
                await _unitOfWork.StartTransaction(cancellationToken);

                #region Update Template
                templateEntity.Name = request.Name;
                templateEntity.Content = request.Content;
                templateEntity.TemplateTypeId = request.TemplateTypeId;
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                #endregion

                #region Delete Old Template Attributes
                var oldAttrList = await templateAttrRepo.GetListAsync(x => x.TemplateId == templateEntity.Id, cancellationToken: cancellationToken);
                if (oldAttrList != null && oldAttrList.Count > 0)
                {
                    if (request.AttributeIdList != null && request.AttributeIdList.Count > 0)
                    {
                        var deletedAttrList = oldAttrList.Where(x => !request.AttributeIdList.Contains(x.AttributeId)).ToList();
                        await templateAttrRepo.DeleteAsync(deletedAttrList, cancellationToken);
                        await _unitOfWork.SaveChangesAsync(cancellationToken);

                        // Yeni eklenecek attribute Id ler tespit ediliyor.
                        request.AttributeIdList = request.AttributeIdList.Where(x => !oldAttrList.Select(y => y.AttributeId).Contains(x)).ToList();
                    }
                }
                #endregion

                #region Add Template Attributes
                if (request.AttributeIdList != null && request.AttributeIdList.Count > 0)
                {
                    List<TemplateAttribute> templateAttributes = request.AttributeIdList.Select(x => new TemplateAttribute()
                    {
                        AttributeId = x,
                        TemplateId = templateEntity.Id
                    }).ToList();
                    await templateAttrRepo.AddAsync(templateAttributes, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }
                #endregion

                await _unitOfWork.CloseTransaction(cancellationToken);

                return ApplicationResult<Empty>.Success();
            }
            catch
            {
                await _unitOfWork.RollbackTransaction(cancellationToken);
                return ApplicationResult<Empty>.Fail();
            }
        }

    }
}
