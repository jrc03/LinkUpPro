using Microsoft.AspNetCore.Http;

namespace LinkUpPro.Application.Interfaces
{
    public interface IFileManager
    {
        string? Upload<TKey>(IFormFile? file, TKey id, string folderName, bool isEditMode = false, string? imagePath = "");
        bool Delete<TKey>(TKey id, string folderName);
    }
}