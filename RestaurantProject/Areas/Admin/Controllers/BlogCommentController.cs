using Microsoft.AspNetCore.Mvc;
using RestaurantProject.DTOs.BlogCommentDtos;
using RestaurantProject.Services.BlogCommentServices;

namespace RestaurantProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BlogCommentController : Controller
    {
        private readonly IBlogCommentService _blogCommentService;

        public BlogCommentController(IBlogCommentService blogCommentService)
        {
            _blogCommentService = blogCommentService;
        }

        public async Task<IActionResult> Index()
        {
            var blogComments = await _blogCommentService.GetAllAsync();
            return View(blogComments);
        }

        public IActionResult CreateBlogComment()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateBlogComment(CreateBlogCommentDto blogCommentDto)
        {
            await _blogCommentService.CreateAsync(blogCommentDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> UpdateBlogComment(string id)
        {
            var blogComment = await _blogCommentService.GetByIdAsync(id);
            return View(blogComment);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBlogComment(UpdateBlogCommentDto blogCommentDto)
        {
            await _blogCommentService.UpdateAsync(blogCommentDto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteBlogComment(string id)
        {
            await _blogCommentService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
