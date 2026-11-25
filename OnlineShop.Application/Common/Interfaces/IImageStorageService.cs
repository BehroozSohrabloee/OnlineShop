
namespace OnlineShop.Application.Common.Interfaces;

public interface IImageStorageService
{
    Task<string> SaveAsync(Stream fileStream, string fileExtension, CancellationToken cancellationToken = default);

    Task DeleteAsync(string imageUrl, CancellationToken cancellationToken = default);
}
