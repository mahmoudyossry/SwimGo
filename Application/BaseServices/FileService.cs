using Microsoft.AspNetCore.Http;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core;
using SwimGo.Core.Global;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using SwimGo.Core.Helper;

namespace SwimGo.Application.Services
{
    public class FileService : IFileService
    {
        private readonly GlobalInfo globalInfo;
        private readonly AppSettingsConfiguration settings;
        private readonly IHostingEnvironment hostingEnvironment;

        public FileService(AppSettingsConfiguration settings, Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment
            , GlobalInfo globalInfo)
        {
            this.settings = settings;
            this.hostingEnvironment = hostingEnvironment;
            this.globalInfo = globalInfo;
        }
        public async Task<string> UploadFile(IFormFile file)
        {
            var path = await UploadFiles(new List<IFormFile> { file });
            return path.FirstOrDefault();
        }

        public async Task<List<string>> UploadFiles(List<IFormFile> files)
        {
            var currentMonth = EgyptDateTime.GetCurrentEgDateTime().ToString("yyyy-MM");

            string pathToSave = Path.Combine(hostingEnvironment.WebRootPath, "UploadedFiles", currentMonth);
            if (!Directory.Exists(pathToSave))
                Directory.CreateDirectory(pathToSave);

            var fileNames = new List<string>();
            foreach (var formFile in files)
            {
                var fileName = Guid.NewGuid()+ Path.GetExtension(formFile.FileName);

                fileName = Regex.Replace(fileName, @"\s+", "");

                var fullPath = Path.Combine(pathToSave, fileName);
                fileNames.Add($"/UploadedFiles/{currentMonth}/{fileName}");
                if (formFile.Length > 0)
                {
                    if (!IsValidExtension(formFile))
                    {
                        throw new AppException(ExceptionEnum.UnsupportedType);
                    }
                    if (formFile.Length > 100 * 1024 * 1024)
                    {
                        throw new AppException(ExceptionEnum.FileSizeExeed);
                    }
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                       await formFile.CopyToAsync(stream);
                    }
                }
                else
                    throw new AppException(ExceptionEnum.InCorrectFileLength);

            }
            return fileNames;
        }
        private bool IsValidExtension(IFormFile postedFile)
        {

            //-------------------------------------------
            //  Check the image extension
            //-------------------------------------------
            var postedFileExtension = Path.GetExtension(postedFile.FileName);
            if (!string.Equals(postedFileExtension, ".doc", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(postedFileExtension, ".docm", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(postedFileExtension, ".docx", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(postedFileExtension, ".dot", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(postedFileExtension, ".dotx", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(postedFileExtension, ".pdf", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(postedFileExtension, ".jpg", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(postedFileExtension, ".png", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(postedFileExtension, ".gif", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(postedFileExtension, ".jpeg", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return true;
        }

    }
}
