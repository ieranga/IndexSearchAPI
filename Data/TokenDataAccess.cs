
using IndexSearchAPI.Models;

namespace IndexSearchAPI.Data
{
    public class TokenDataAccess: ITokenDataAccess
    {
        public string AccessToken { get; set; }

        public void SetAccessToken(string accessToken)
        {
            AccessToken = accessToken;
        }

        //use key values

        public string GetAccessToken()
        {
            return AccessToken;
        }

        /* private Dictionary<string, string> _tokens = new Dictionary<string, string>();

         public void SetAccessToken(string accessToken)
         {
             string tokenKey = Guid.NewGuid().ToString();
             _tokens[tokenKey] = accessToken;
         }

         public string GetAccessToken(string tokenKey)
         {
             return _tokens.ContainsKey(tokenKey) ? _tokens[tokenKey] : null;
         }*/

    }
}
