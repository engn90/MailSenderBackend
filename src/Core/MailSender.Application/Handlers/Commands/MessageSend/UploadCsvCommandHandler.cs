
using MailSender.Application.Extensions;
using MailSender.Application.Handlers.Commands.MessageSend.RequestModels;
using MailSender.Application.Handlers.Commands.MessageSend.ViewModel;
using MailSender.Application.Interfaces.DataAccess;
using MailSender.Application.Interfaces.File;
using MailSender.Application.Interfaces.Logging;
using MailSender.Application.Models.Common;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace MailSender.Application.Handlers.Commands.MessageSend
{
    public class UploadCsvCommandHandler : IRequestHandler<UploadCsvCommandRequest, ApplicationResult<UploadCsvVM>>
    {
        private readonly IConfiguration _configuration;
        private readonly IHostEnvironment _hostingEnvironment;
        private readonly ICsvProcess _csvProcess;
        private readonly IAppLogger<UploadCsvCommandHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;
        public UploadCsvCommandHandler(IUnitOfWork unitOfWork, IConfiguration configuration, IHostEnvironment environment, ICsvProcess csvProcess, IAppLogger<UploadCsvCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _hostingEnvironment = environment;
            _csvProcess = csvProcess;
            _logger = logger;
        }
        public async Task<ApplicationResult<UploadCsvVM>> Handle(UploadCsvCommandRequest request, CancellationToken cancellationToken)
        {
            string csvUploadFolderName = _configuration.GetValue<string>("Project:CsvUploadFolderName");
            if (string.IsNullOrEmpty(csvUploadFolderName))
                return ApplicationResult<UploadCsvVM>.Fail("Could not be found csv upload folder name");

            string uploadedPath = Path.Combine(_hostingEnvironment.ContentRootPath, csvUploadFolderName);
            if (!Directory.Exists(uploadedPath))
            {
                Directory.CreateDirectory(uploadedPath);
            }
            
            string filePath = Path.Combine(uploadedPath, $"{Path.GetFileNameWithoutExtension(request.File.FileName)}-{DateTime.UtcNow.Ticks}{Path.GetExtension(request.File.FileName)}");
            using (Stream fileStream = new FileStream(filePath, FileMode.Create))
            {
                await request.File.CopyToAsync(fileStream);
            }

            int messageGroupId = 0;

            string errMsg = String.Empty;

            var firstRow = _csvProcess.GetRecords(filePath, out errMsg, 1);
            if (!string.IsNullOrEmpty(errMsg))
            {
                _logger.LogError(errMsg);
                return ApplicationResult<UploadCsvVM>.Fail("Error has occured while reading file.");
            }

            var headers = _csvProcess.GetColumnHeaders(filePath, out errMsg);
            string keyHeader = "key".GetSmiliarString(headers);
            if (firstRow != null)
            {
                var data = firstRow[0];
                if (data.ContainsKey(keyHeader))
                {
                    var messageGroupKey = data[keyHeader];
                    int.TryParse(messageGroupKey, out messageGroupId);
                }
            }

            if (messageGroupId == 0)
            {
                messageGroupId = await GetDefaultMessageGroup(cancellationToken);
            }

            var result = new UploadCsvVM()
            {
                FilePath = filePath,
                MessageGroupId = messageGroupId
            };
            return ApplicationResult<UploadCsvVM>.Success(result);
        }

        private async Task<int> GetDefaultMessageGroup(CancellationToken cancellationToken)
        {
            try
            {
                var repo = _unitOfWork.GetRepositoryAsync<Domain.Entities.MailSender.MessageGroup>();
                var entity = await repo.SingleAsync(x => x.IsDefault == true, cancellationToken: cancellationToken);
                if (entity != null)
                    return entity.Id;
            }
            catch
            {
            }
            return 0;
        }
    }
}
