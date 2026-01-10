using Microsoft.AspNetCore.Mvc;

namespace EtaBackend.Controllers
{
    [ApiController]
    [Route("api/test")]
    public class TestController : ControllerBase
    {
        private readonly EtaAuthService _authService;

        public TestController(EtaAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Get ETA access token (POST)
        /// Optional 'onbehalfof' header for intermediary login
        /// </summary>
        /// <param name="onBehalfOf">Optional taxpayer registration number</param>
        [HttpPost("token")]
        public async Task<IActionResult> GetToken([FromHeader(Name = "onbehalfof")] string? onBehalfOf = null)
        {
            try
            {
                var token = await _authService.GetAccessTokenAsync(onBehalfOf);
                return Ok(new { access_token = token });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
