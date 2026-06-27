using LinkUpPro.Application.Interfaces;

namespace LinkUpPro.Shared.Services
{
    public class FileManager : IFileManager
    {
        private static readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        public string? Upload<TKey>(Stream? file, TKey id, string folderName, string? fileName, bool isEditMode = false, string? imagePath = "")
        {
            if (isEditMode && file is null)
                return imagePath;

            if (file is null || file.Length <= 0 )
                return "El archivo seleccionado está vacío o corrupto.";


            if (file.Length > 5242880)
            {
                return "La imagen seleccionada no puede superar los 5mb.";
            }

            var idString = id?.ToString();
            if (string.IsNullOrWhiteSpace(idString))
                return string.Empty;

            if (string.IsNullOrWhiteSpace(fileName))
                return string.Empty;

            var extension = Path.GetExtension(fileName)?.ToLowerInvariant() ?? string.Empty;
            if (!_allowedExtensions.Contains(extension))
                return string.Empty;

            string basePath = $"Images/{folderName}/{idString}";
            string absolutePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", basePath);

            if (!Directory.Exists(absolutePath))
                Directory.CreateDirectory(absolutePath);

            string newFileName = $"{Guid.NewGuid()}{extension}";
            string fullFilePath = Path.Combine(absolutePath, newFileName);

            using (var stream = new FileStream(fullFilePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            if (isEditMode && !string.IsNullOrWhiteSpace(imagePath))
            {
                string[] parts = imagePath.Split('/');
                string oldFileName = parts[^1];
                string oldFullPath = Path.Combine(absolutePath, oldFileName);

                if (File.Exists(oldFullPath))
                    File.Delete(oldFullPath);
            }

            return $"/{basePath}/{newFileName}";
        }

        public bool Delete<TKey>(TKey id, string folderName)
        {
            var idString = id?.ToString();
            if (string.IsNullOrWhiteSpace(idString))
                return false;

            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", folderName, idString);

            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
                return true;
            }

            return false;
        }
    }
}
