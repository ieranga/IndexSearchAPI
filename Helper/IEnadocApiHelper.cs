using IndexSearchAPI.Models;

namespace IndexSearchAPI.Helper
{
    public interface IEnadocApiHelper
    {
        Task<EnadocToken> GetAccessTokenAsyc(string clientId, string clientSecret, string authCode, string url);
        Task<EnadocToken> GetRefreshTokenAsyc(string clientId, string clientSecret, string token, string url);
        Task<List<Library>> GetLibrariesAsync(string accessToken, string url);
        Task<List<IndexProperty>> GetIndexesAsync(string accessToken, long libraryId, string url);
        Task<User> GetMe(string url, string accessToken);
        Task<string> GetAuthorizationUrl();
        Task<string> GetReport(string url, string requestBody, string accesstoken);
        Task<string> getDocumentUrl(string url, string requestBody, string accessToken);
    }
}
