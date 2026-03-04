using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Application.Services.Interfaces
{
    public interface IFileService
    {
        Task<string> UploadFile(IFormFile file);
        Task<List<string>> UploadFiles(List<IFormFile> files);
    }
}
