using High_Performance_Redis_API.Utilities.Results;

namespace High_Performance_Redis_API.Services.Interfaces
{
    public interface IFileService
    {
        public Task<ServiceResult<string>> UploadFileAsync(IFormFile file,string folderName);
        public ServiceResult<bool> DeleteFile(string? filePath);
    }
}
