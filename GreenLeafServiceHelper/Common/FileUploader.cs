using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;

namespace CommonBLL
{
    public static class FileUploader
    {
        public static string documentPath = @"c:\MERPDoc\";
        public static string Upload(string Base64File, string FolderName, string FileName, IWebHostEnvironment hostingEnvironment)
        {
            string fileType = FileName.Substring(FileName.LastIndexOf(".") + 1);
            string generatedFileName = Guid.NewGuid().ToString() + "." + fileType;
            string rootPath = Path.Combine(hostingEnvironment.WebRootPath, "Images");
            string targetPath = Path.Combine(rootPath, FolderName);
            string fullPath = Path.Combine(targetPath, generatedFileName);
            if (Base64File.Contains(","))
            {
                string base64FileWithoutType = Base64File.Substring(Base64File.IndexOf(",") + 1);
                byte[] fileInByteArray = Convert.FromBase64String(base64FileWithoutType);
                using (FileStream fileStream = new FileStream(fullPath, FileMode.CreateNew))
                {
                    fileStream.Write(fileInByteArray, 0, fileInByteArray.Length);
                }
            }
            return generatedFileName;
        }
        public static string UploadPdf(string Base64File, string FolderName, IWebHostEnvironment hostingEnvironment)
        {
            string generatedFileName = Guid.NewGuid().ToString() + ".pdf";
            //string rootPath = Path.Combine(hostingEnvironment.WebRootPath, "Pdf");
            string targetPath = Path.Combine(documentPath, FolderName);
            string fullPath = Path.Combine(targetPath, generatedFileName);
            if (Base64File.Contains(","))
            {
                string base64FileWithoutType = Base64File.Substring(Base64File.IndexOf(",") + 1);
                byte[] fileInByteArray = Convert.FromBase64String(base64FileWithoutType);
                using (FileStream fileStream = new FileStream(fullPath, FileMode.CreateNew))
                {
                    System.IO.BinaryWriter writer = new BinaryWriter(fileStream);
                    writer.Write(fileInByteArray, 0, fileInByteArray.Length);
                    writer.Close();
                }
            }
            return generatedFileName;
        }
        public static string UploadByteType(byte[] fileInByteArray, string FolderName, string FileName, IWebHostEnvironment hostingEnvironment)
        {
            string fileType = FileName.Substring(FileName.LastIndexOf(".") + 1);
            string generatedFileName = Guid.NewGuid().ToString() + "." + fileType;
            string rootPath = Path.Combine(hostingEnvironment.WebRootPath, "Images");
            string targetPath = Path.Combine(rootPath, FolderName);
            string fullPath = Path.Combine(targetPath, generatedFileName);
            using (FileStream fileStream = new FileStream(fullPath, FileMode.CreateNew))
            {
                fileStream.Write(fileInByteArray, 0, fileInByteArray.Length);
            }
            return generatedFileName;
        }
        public static bool CopyFile(string sourceFolder, string destinationFolder, string fileName, IWebHostEnvironment hostingEnvironment)
        {
            if (fileName != null)
            {
                string rootPath = Path.Combine(hostingEnvironment.WebRootPath, "Images");
                string sourcePath = Path.Combine(rootPath, sourceFolder, fileName);
                string destinationPath = Path.Combine(rootPath, destinationFolder, fileName);
                if (File.Exists(sourcePath) && !File.Exists(destinationPath))
                {
                    File.Copy(sourcePath, destinationPath);
                }
                return true;
            }
            return false;
        }
        public static string UploadFileToCDrive(string Base64File, string FolderName, string FileName)
        {
            string path = documentPath + FolderName;
            if (!Directory.Exists(path))
            {
                DirectoryInfo di = Directory.CreateDirectory(path);
            }
            string fileType = FileName.Substring(FileName.LastIndexOf(".") + 1);
            string generatedFileName = Guid.NewGuid().ToString() + "." + fileType;

            //string rootPath = Path.Combine(path, "Images");
            //string targetPath = Path.Combine(rootPath, FolderName);
            string fullPath = Path.Combine(path, generatedFileName);
            if (Base64File.Contains(","))
            {
                string base64FileWithoutType = Base64File.Substring(Base64File.IndexOf(",") + 1);
                byte[] fileInByteArray = Convert.FromBase64String(base64FileWithoutType);
                using (FileStream fileStream = new FileStream(fullPath, FileMode.CreateNew))
                {
                    fileStream.Write(fileInByteArray, 0, fileInByteArray.Length);
                }
            }
            return generatedFileName;
        }
        public static string CopyFileFromCDrive(string sourceFolder, string destinationFolder, string fileName)
        {            
            if (fileName != null)
            {
                string sourcePath = Path.Combine(documentPath , sourceFolder, fileName);
                string destinationPath = Path.Combine(documentPath, destinationFolder, fileName);
                if (File.Exists(sourcePath) && !File.Exists(destinationPath))
                {
                    File.Copy(sourcePath, destinationPath);
                }
                return fileName;
            }
            return null;
        }
    }
}
