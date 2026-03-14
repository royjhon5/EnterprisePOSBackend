using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace EnterprisePOS.API.Services.BlobStorageServices
{
    public class StorageBlobService : IStorageBlobService
    {
        private readonly IConfiguration _config;

        public StorageBlobService(IConfiguration config)
        {
            _config = config;
        }

        public async Task DeleteFileAsync(string containerName, string blobName)
        {
            BlobContainerClient container = new BlobContainerClient(_config["BlobConnectionString"], containerName);

            BlobClient blob = container.GetBlobClient(blobName);

            await blob.DeleteIfExistsAsync();
        }

        public async Task UploadFileAsync(string containerName, string blobName, Stream fileStream, string contentType)
        {
            BlobContainerClient container = new BlobContainerClient(_config["BlobConnectionString"], containerName);

            container.CreateIfNotExists();

            BlobClient blob = container.GetBlobClient(blobName);

            await blob.UploadAsync(fileStream, new BlobHttpHeaders { ContentType = contentType });
        }

        public async Task<byte[]> GetFileAsync(string containerName, string blobName)
        {
            BlobContainerClient container = new BlobContainerClient(_config["BlobConnectionString"], containerName);

            container.CreateIfNotExists();

            var client = container.GetBlobClient(blobName);

            return await ConvertBlobToByte(client);
        }

        private static async Task<byte[]> ConvertBlobToByte(BlobClient client)
        {
            byte[] fileData;

            await using (var ms = new MemoryStream())
            {
                client.DownloadToAsync(ms).GetAwaiter().GetResult();
                fileData = ms.ToArray();
            }

            return fileData;
        }
    }
}
