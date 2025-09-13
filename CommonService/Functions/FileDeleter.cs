using Microsoft.AspNetCore.Hosting;

namespace CommonBLL
{
    public static class FileDeleter
    {
        public static bool Delete(string fileName, string folderName, IHostingEnvironment hostingEnvironment)
        {
            if (fileName != null)
            {
                string imageFolderPath = Path.Combine(hostingEnvironment.WebRootPath, "Images");
                string targetPath = Path.Combine(imageFolderPath, folderName);
                string fullPath = Path.Combine(targetPath, fileName);
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    return true;
                }
            }
            return false;
        }
        public static bool DeleteFormCDrive(string fileName, string folderName)
        {
            if (fileName != null)
            {
                string imageFolderPath = FileUploader.documentPath + folderName;
                string fullPath = Path.Combine(imageFolderPath, fileName);
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    return true;
                }
            }
            return false;
        }
    }
}
