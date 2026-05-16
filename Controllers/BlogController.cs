using Microsoft.AspNetCore.Mvc;
using BlogActivity.Models;

namespace BlogActivity.Controllers
{
    [Route("Blog")]
    public class BlogController : Controller
    {
        private List<Post> GetMockPosts()
        {
            return new List<Post>
            {
                new Post
                {
                    Id = 1,
                    Title = "My First Blog Post",
                    Content = "This is the content of my first blog post.",
                    Author = "Denrick"
                },
                new Post
                {
                    Id = 2,
                    Title = "Learning MVC",
                    Content = "MVC separates an app into Models, Views, and Controllers.",
                    Author = "Denrick"
                },
                new Post
                {
                    Id = 3,
                    Title = "C# is a great language",
                    Content = "C# is a fun and intuitive tool for learning the MVC framework and building web applications in general.",
                    Author = "Denrick"
                }
            };
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public IActionResult Index()
        {
            var posts = GetMockPosts();
            return View(posts);
        }

        [HttpGet("Details/{id:int}")]
        public IActionResult Details(int id)
        {
            List<Post> posts = GetMockPosts();

            Post? post = posts.FirstOrDefault(p => p.Id == id);

            if (post == null)
            {
                return NotFound();
            }

            return View(post);
        }
    }
}