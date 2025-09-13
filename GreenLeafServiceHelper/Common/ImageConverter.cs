using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;

namespace CommonBLL
{
    public static class ImageConverter
    {
        public static string ConvertToBase64(string folderName, string fileName, IWebHostEnvironment hostingEnvironment)
        {
            string base64ImageRepresentation = "";
            string rootPath = Path.Combine(hostingEnvironment.WebRootPath, "Images");
            string targetPath = Path.Combine(rootPath, folderName);
            string fullPath = Path.Combine(targetPath, fileName);

            if (File.Exists(fullPath))
            {
                string fileType = "data:image/"+ fileName.Substring(fileName.LastIndexOf(".") + 1) + ";base64,";
                byte[] imageArray = System.IO.File.ReadAllBytes(fullPath);
                base64ImageRepresentation = fileType + Convert.ToBase64String(imageArray);
            }

            return base64ImageRepresentation;
        }
        public static string ConvertToBase64FormCDrive(string folderName, string fileName)
        {
            string path = FileUploader.documentPath + folderName;
            string base64ImageRepresentation = "";
            string fullPath = Path.Combine(path, fileName);

            if (File.Exists(fullPath))
            {
                string fileType = "data:image/" + fileName.Substring(fileName.LastIndexOf(".") + 1) + ";base64,";
                byte[] imageArray = System.IO.File.ReadAllBytes(fullPath);
                base64ImageRepresentation = fileType + Convert.ToBase64String(imageArray);
            }

            return base64ImageRepresentation;
        }
    }
}
