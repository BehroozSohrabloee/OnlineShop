
using Microsoft.AspNetCore.Hosting;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Infrastructure.Storage;

public sealed class LocalImageStorageService : IImageStorageService
{
    private readonly string _uploadDirectory;
    private readonly string _requestPath = "/uploads/products";

    public LocalImageStorageService(IWebHostEnvironment environment)
    {
        _uploadDirectory = Path.Combine(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"), "uploads", "products");

        Directory.CreateDirectory(_uploadDirectory);
    }

    public async Task<string> SaveAsync(
        Stream fileStream,
        string fileExtension,
        CancellationToken cancellationToken = default)
    {
        var fileName = $"{Guid.NewGuid():N}{fileExtension.ToLowerInvariant()}";

        var filePath = Path.Combine(_uploadDirectory, fileName);

        await using var destinationStream = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true);

        await fileStream.CopyToAsync(
            destinationStream,
            cancellationToken);

        return $"{_requestPath}/{fileName}";
    }

    public Task DeleteAsync(
        string imageUrl,
        CancellationToken cancellationToken = default)
    {
        var fileName = Path.GetFileName(imageUrl);

        if (string.IsNullOrWhiteSpace(fileName))
            return Task.CompletedTask;

        var filePath = Path.Combine(_uploadDirectory, fileName);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        return Task.CompletedTask;
    }
}
