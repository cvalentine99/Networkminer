using System;
using System.Threading.Tasks;
using SharedUtils;

namespace NetworkMiner.Services
{
    public class UpdateService
    {
        public static readonly UpdateService Instance = new UpdateService();

        private UpdateService() { }

        public async Task<(bool hasUpdate, Version? latestVersion, string? releasePost, string? downloadUrl, string? error)> CheckForUpdatesAsync(Version currentVersion)
        {
            return await Task.Run(() =>
            {
                try
                {
                    // Format used by original NetworkMiner
                    string productCode = "1" + currentVersion.Major + currentVersion.Minor + currentVersion.Build;
                    
                    string releasePost;
                    string downloadUrl;
                    Version latestVersion = ApiUtils.GetLatestVersion(productCode, out releasePost, out downloadUrl);

                    if (latestVersion > currentVersion)
                    {
                        return (true, latestVersion, releasePost, downloadUrl, (string?)null);
                    }
                    else
                    {
                        return (false, latestVersion, (string?)null, (string?)null, (string?)null);
                    }
                }
                catch (Exception ex)
                {
                    return (false, (Version?)null, (string?)null, (string?)null, ex.Message);
                }
            });
        }
    }
}
