namespace UploadProgressAPI.Models
{
    public interface IGetTodayResult
    {
        public Task GetTodayProcessResultAsync(string userName, string token);
    }
}
