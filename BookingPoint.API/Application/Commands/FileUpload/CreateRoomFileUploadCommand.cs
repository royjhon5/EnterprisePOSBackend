using MediatR;

namespace EnterprisePOS.API.Application.Commands.FileUpload
{
    public record CreateRoomFileUploadCommand(long RoomId, IFormFile File, string Folder): IRequest<CommandResult<string>>
    {
    }
}
