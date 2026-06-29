namespace GymManagement.Services
{
    public interface IFileService
    {
        Task<string?> SaveImageAsync(IFormFile file, string subFolder);
        void DeleteImage(string? filePath);
    }
}
