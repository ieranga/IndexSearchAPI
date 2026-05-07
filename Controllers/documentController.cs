using Microsoft.AspNetCore.Mvc;
using IndexSearchAPI.Data;
using IndexSearchAPI.Models;
//using IndexSearchAPI.Models.NICDTO;
using IndexSearchAPI.Helper;
//using IndexSearchAPI.Data;
using Microsoft.AspNetCore.Identity;
using IndexSearchAPI.Models;
using Newtonsoft.Json;
//using Microsoft.Extensions.Caching.Distributed;

namespace IndexSearchAPI.Controllers
{
    [Route("api/document")]
    [ApiController]
    public class documentController: ControllerBase
    {

        private readonly IEnadocApiHelper _enadocApiHelper;
        private readonly ITokenDataAccess _tokenAccess;
        private readonly IConfiguration _configuration;

        public documentController(IEnadocApiHelper enadocApiHelper, ITokenDataAccess tokenDataAccess, IConfiguration configuration)
        {
            _enadocApiHelper = enadocApiHelper;
            _tokenAccess = tokenDataAccess;
            _configuration = configuration;
        }


        [HttpGet]
        [Route("isAuthenticated")]
        public async Task<ActionResult<bool>> IsAuthenticated()
        {
            try
            {
                var url = _configuration["ApiSettings:EnadocBaseUrl"];
                var accessToken = _tokenAccess.GetAccessToken();

                var currentUser = await _enadocApiHelper.GetMe(url, accessToken);
                if (currentUser != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception occurred: " + ex.Message);
                return BadRequest("An error occurred while fetching the authorization URL.");
            }
        }


        [HttpGet]
        [Route("redirectURL")]
        public async Task<ActionResult<string>> getRedirectURL()
        {
            try
            {
                var URL = await _enadocApiHelper.GetAuthorizationUrl();
                if (URL == null)
                {
                    return BadRequest("not found");
                }

                return URL;
            }
            catch (Exception ex)
            {
                return BadRequest("error");
            }
            
        }
        

        [HttpPost]
        [Route("reportData")]
        public async Task<ActionResult> GetReportData([FromBody] ReportData reportData)
        {
            var accessToken = _tokenAccess.GetAccessToken();
            var url = _configuration["ApiSettings:EnadocBaseUrl"];
            var requestBody = JsonConvert.SerializeObject(reportData);
            var requestData = await _enadocApiHelper.GetReport(url, requestBody, accessToken);

            if (requestData != null)
            {
                return Ok(requestData);
            }
            return NotFound();
        }


        //This is temporarily not access.
        [HttpPost]
        [Route("reportDataByPage")]
        public async Task<ActionResult> GetReportDataByPage([FromBody] ReportData reportData, [FromQuery] int page = 1, [FromQuery] int pageSize = 1000)
        {
            var accessToken = _tokenAccess.GetAccessToken();
            var url = _configuration["ApiSettings:EnadocBaseUrl"];
            var requestBody = JsonConvert.SerializeObject(reportData);
            var rawData = await _enadocApiHelper.GetReport(url, requestBody, accessToken);

            if (string.IsNullOrEmpty(rawData))
                return NotFound();
            // Deserialize response
            var allData = JsonConvert.DeserializeObject<List<dynamic>>(rawData);
            // Apply pagination
            var pagedData = allData.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            // Send total count (optional)
            return Ok(new
            {
                totalRecords = allData.Count,
                records = pagedData
            });
        }



        [HttpGet]
        [Route("allLibraries")]
        public async Task<ActionResult<List<Library>>> Getlibries()
        {
            if (_tokenAccess.GetAccessToken() == null)
            {
                return BadRequest("Access token not found.");
            }

            var accessToken = _tokenAccess.GetAccessToken();
            var url = _configuration["ApiSettings:EnadocBaseUrl"];

            var libraries = await _enadocApiHelper.GetLibrariesAsync(accessToken, url);

            if (libraries == null)
            {
                return NotFound();
            }
            return Ok(libraries);
        }


        [HttpGet]
        [Route("getIndexes")]
        public async Task<ActionResult<List<IndexProperty>>> getIndexes ([FromQuery(Name = "ID")] string SelectedUGid)
        {
            if (_tokenAccess.GetAccessToken() == null)
            {
                return BadRequest("Access token not found.");
            }

            if (long.TryParse(SelectedUGid, out long groupId))
            {
                var accessToken = _tokenAccess.GetAccessToken();
                var url = _configuration["ApiSettings:EnadocBaseUrl"];
                var indexes = await _enadocApiHelper.GetIndexesAsync(accessToken, groupId, url);

                if (indexes == null)
                {

                    return NotFound();
                }

                return Ok(indexes);
            }
            else
            {
                return BadRequest("Invalid ID format. Expected a long integer.");
            }
        }

        [HttpPost]
        [Route("viewDocument")]
        public async Task<ActionResult> ViewDocument([FromBody] DocumentData documentData)
        {
            var accessToken = _tokenAccess.GetAccessToken();

            var requestBody = JsonConvert.SerializeObject(documentData);
            var url = _configuration["ApiSettings:EnadocBaseUrl"];

            var documentUrl = await _enadocApiHelper.getDocumentUrl(url, requestBody, accessToken);

            if (documentUrl == null)
            {
                return NotFound("URL not existing");
            }

            return Ok(documentUrl);
        }

        [HttpGet]
        [Route("authorization")]
        public async Task<ActionResult<string>> OauthCodeConsumer(string code)
        {
            var clientId = _configuration["AppAccess:clientId"];
            var clientSecret = _configuration["AppAccess:clientSecret"];
            var url = _configuration["ApiSettings:EnadocBaseUrl"];

            var accessTokenData = await _enadocApiHelper.GetAccessTokenAsyc(clientId, clientSecret, code, url);
            if (accessTokenData == null)
            {
                return BadRequest("Not found");
            }
            var appAccessToken = accessTokenData.access_token;
            _tokenAccess.SetAccessToken(appAccessToken);
            var appRedirection = _configuration["ApiSettings:EnadocRedirection"];
            return Redirect(appRedirection /*+"?auth=gggjgkillihi"*/);
        }

    }
}
