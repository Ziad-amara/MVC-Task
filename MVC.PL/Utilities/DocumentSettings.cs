namespace MVC.PL.Utilities
{
    public static class DocumentSettings
    {
        public const string ImageFolderName = "Images";
        public const string DefaultImageName = "images.png";

        public static string UploadFile(IFormFile file, string folderName)
        {
            // Images
            // 1. Create FolderPath
            //string folderPath = Directory.GetCurrentDirectory() + @"wwwroot\Files" + folderName;
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\Files", folderName);
            Directory.CreateDirectory(folderPath);
            // 2. Create a Unique File Name
            string fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
            // 3. Create File Path
            string filePath = Path.Combine(folderPath, fileName); // D:\\newFolder\MvcDemo\Demo.Pl\wwwroot\files\folderName\File Name
            // 4. Create a File Steam to Save the file as data per time
            using var stream = new FileStream(filePath, FileMode.Create);
            // 5. Copy the file to file stream
            file.CopyTo(stream);
            // 6. Return File Name
            return fileName;
        }

        public static void DeleteFile(string fileName, string folderName)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\Files", folderName, Path.GetFileName(fileName)); // D:\\newFolder\MvcDemo\Demo.Pl\wwwroot\files\folderName\File Name

            if (File.Exists(filePath))
                File.Delete(filePath);
        }

        public static bool IsImage(IFormFile? file)
        {
            if (file is null || file.Length == 0)
                return false;

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return extension is ".jpg" or ".jpeg" or ".png" or ".gif" or ".webp";
        }
    }
}
