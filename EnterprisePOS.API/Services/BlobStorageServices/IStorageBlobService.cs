namespace EnterprisePOS.API.Services.BlobStorageServices
{
    public interface IStorageBlobService
    {
        Task UploadFileAsync(string containerName, string blobName,
                      Stream fileStream, string contentType);

        Task DeleteFileAsync(string containerName, string blobName);

        Task<byte[]> GetFileAsync(string containerName, string blobName);
    }
}
