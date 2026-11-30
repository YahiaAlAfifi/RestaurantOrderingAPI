using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orders.Core.ViewModels;
using Orders.Infrastructure.HttpRequests;

namespace Orders.API.Controllers
{
    public class ExternalApiController : BaseController
    {
        private const string PostsUrl =
            "https://jsonplaceholder.typicode.com/posts";

        private readonly IHttpRequestService _httpRequestService;

        public ExternalApiController(
            IHttpRequestService httpRequestService)
        {
            _httpRequestService = httpRequestService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetPosts()
        {
            var result = await _httpRequestService.SendRequest<
                List<PostViewModel>,
                object>(
                    PostsUrl,
                    HttpMethod.Get);

            if (!result.Success)
            {
                return StatusCode(
                    result.StatusCode,
                    result.ErrorResult);
            }

            return Ok(await GetResponse(
                result.SuccessResult ?? new List<PostViewModel>()));
        }
    }
}
