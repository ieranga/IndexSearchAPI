namespace IndexSearchAPI.Data
{
    public interface ITokenDataAccess
    {
        string GetAccessToken();
        void SetAccessToken(string accessToken);
    }
}
