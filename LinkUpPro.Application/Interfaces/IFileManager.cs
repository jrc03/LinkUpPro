namespace LinkUpPro.Application.Interfaces
{
    public interface IFileManager
    {
        string? Upload<TKey>(Stream? file, TKey id, string folderName, string? fileName, bool isEditMode = false, string? imagePath = "");
        bool Delete<TKey>(TKey id, string folderName);
    }
}