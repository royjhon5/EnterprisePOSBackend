using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Domain.Entities.Rooms;
using EnterprisePOS.API.Models.DTO.BlobStorage;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.BlobStorageServices;
using EnterprisePOS.API.Services.Validations.Props;
using MediatR;
using Microsoft.Extensions.Options;

namespace EnterprisePOS.API.Application.Commands.FileUpload
{
    public class CreateRoomFileUploadCommandHandler: IRequestHandler<CreateRoomFileUploadCommand, CommandResult<string>>, IMediatorHandler
    {
        private readonly IStorageBlobService _blobService;
        private readonly BlobContainerDTO _blobContainerOptions;
        private readonly EnterprisePOSDbContext _context;

        public CreateRoomFileUploadCommandHandler(IStorageBlobService storageBlobService,
            IOptions<BlobContainerDTO> blobContainerOptions,
            EnterprisePOSDbContext context)
        {
            _context = context;
            _blobService = storageBlobService;
            _blobContainerOptions = blobContainerOptions.Value;
        }

        public async Task<CommandResult<string>> Handle(CreateRoomFileUploadCommand request, CancellationToken cancellationToken)
        {
            var validator = new Validator();
            validator.IsNumber(request.RoomId, nameof(request.RoomId), true).Min(1).Max(10);
            validator.IsString(request.Folder, nameof(request.Folder), true).Min(1).Max(75);
            validator.IsString(request.File.FileName, nameof(request.File.Name), true).Min(1).Max(75);

            if (validator.ContainsError())
            {
                return new CommandResult<string>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ValidatorError = validator.AsValidationError()
                };
            }

            string dir = $"{request.Folder}/{request.RoomId}-{DateTime.UtcNow.ToString("mm-dd-yyyy")}";

            await _blobService.UploadFileAsync(_blobContainerOptions.MainContainer,
                        $"{dir}/{Path.GetFileName(request.File.FileName)}",
                        request.File.OpenReadStream(),
                        request.File.ContentType);
    
            string filePath = $"{_blobContainerOptions.BlobMainPath}/{_blobContainerOptions.MainContainer}/{dir}/{Path.GetFileName(request.File.FileName)}";

            await _context.RoomImages.AddAsync(new Domain.Entities.Rooms.RoomImage()
            {
                RoomId = request.RoomId,
                ImageUrl = filePath,
            });

            return new CommandResult<string>
            {
                Response = filePath
            };
        }
    }
}
