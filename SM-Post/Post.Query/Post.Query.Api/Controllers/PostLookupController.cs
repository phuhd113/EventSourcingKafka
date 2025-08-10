using CQRS.Core.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Post.Common.DTOs;
using Post.Query.Api.DTOs;
using Post.Query.Api.Queries;
using Post.Query.Domain.Entities;
using Post.Query.Infrastructure.Dispatchers;

namespace Post.Query.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PostLookupController : ControllerBase
    {
        private readonly ILogger<PostLookupController> _logger;
        private readonly IQueryDispatcher<PostEntity> _queryDispatcher;

        public PostLookupController(ILogger<PostLookupController> logger, IQueryDispatcher<PostEntity> queryDispatcher)
        {
            _logger = logger;
            _queryDispatcher = queryDispatcher;
        }

        // Endpoint để lấy tất cả các bài đăng.
        [HttpGet]
        public async Task<IActionResult> GetAllPostsAsync()
        {
            try
            {
                var posts = await _queryDispatcher.SendAsync(new FindAllPostsQuery());

                // Nếu không có bài đăng nào, trả về 200 OK với danh sách rỗng.
                return NormalResponse(posts);
            }
            catch (Exception ex)
            {
                const string SAFE_ERROR_MESSAGE = "Error while processing request to find all posts!";
                _logger.LogError(ex, SAFE_ERROR_MESSAGE);
                return ErrorResponse(ex, SAFE_ERROR_MESSAGE);
            }
        }

        // Endpoint để lấy một bài đăng bằng ID của nó.
        [HttpGet("byId/{postId}")]
        public async Task<IActionResult> GetPostByIdAsync(Guid postId)
        {
            try
            {
                var posts = await _queryDispatcher.SendAsync(new FindPostByIdQuery { Id = postId });

                // Nếu không tìm thấy bài đăng nào, trả về 204 NoContent.
                return NormalResponse(posts);
            }
            catch (Exception ex)
            {
                const string SAFE_ERROR_MESSAGE = "Error while processing request to post by id!";
                _logger.LogError(ex, SAFE_ERROR_MESSAGE);
                return ErrorResponse(ex, SAFE_ERROR_MESSAGE);
            }
        }

        // Endpoint để lấy các bài đăng theo tác giả.
        [HttpGet("byAuthor/{author}")]
        public async Task<IActionResult> GetPostsByAuthorAsync(string author)
        {
            try
            {
                var posts = await _queryDispatcher.SendAsync(new FindPostsByAuthorQuery { Author = author });

                // Nếu không tìm thấy bài đăng nào, trả về 204 NoContent.
                return NormalResponse(posts);
            }
            catch (Exception ex)
            {
                const string SAFE_ERROR_MESSAGE = "Error while processing request to post by id!";
                return ErrorResponse(ex, SAFE_ERROR_MESSAGE);
            }
        }
        // Endpoint để lấy các bài đăng bao gồm comment.
        [HttpGet("withComments")]
        public async Task<IActionResult> GetPostsWithCommentsAsync()
        {
            try
            {
                var posts = await _queryDispatcher.SendAsync(new FindPostsWithCommentsQuery());

                // Nếu không tìm thấy bài đăng nào, trả về 204 NoContent.
                return NormalResponse(posts);
            }
            catch (Exception ex)
            {
                const string SAFE_ERROR_MESSAGE = "Error while processing request to find posts with comments!";
                return ErrorResponse(ex, SAFE_ERROR_MESSAGE);
            }
        }

        // Endpoint để lấy các bài đăng bao gồm comment.
        [HttpGet("withLikes/{numberOfLikes}")]
        public async Task<IActionResult> GetPostsWithLikesAsync(int numberOfLikes)
        {
            try
            {
                var posts = await _queryDispatcher.SendAsync(new FindPostsWithLikesQuery { NumberOfLikes = numberOfLikes });

                // Nếu không tìm thấy bài đăng nào, trả về 204 NoContent.
                return NormalResponse(posts);
            }
            catch (Exception ex)
            {
                const string SAFE_ERROR_MESSAGE = "Error while processing request to find posts with likes !";
                return ErrorResponse(ex, SAFE_ERROR_MESSAGE);
            }
        }

        private ActionResult NormalResponse(List<PostEntity> posts)
        {
            if (posts == null || !posts.Any())
            {
                return NoContent();
            }

            return Ok(new PostLookupResponse
            {
                Posts = posts,
                Message = $"Successfully returned {posts.Count} post(s)!"
            });
        }
        private ActionResult ErrorResponse(Exception ex, string safeErrorMessage)
        {
            _logger.LogError(ex, safeErrorMessage);
            return StatusCode(StatusCodes.Status500InternalServerError,
                new BaseResponse { Message = safeErrorMessage });
        }
    }
}
