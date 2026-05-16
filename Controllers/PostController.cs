using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SyncSyntax.Data;
using SyncSyntax.Models;
using SyncSyntax.Models.viewmodels;
using System.Reflection.Metadata.Ecma335;

namespace SyncSyntax.Controllers
{
   
    public class PostController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string[] _allowedExtensions = { ".jpg",".jpeg", ".png" };
        private object _conntext;
        public PostController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }
        [HttpGet]
        public IActionResult Index( int? categoryId)
        {
            var postQuery = _context.Posts.Include(p => p.Category).AsQueryable();
            if (categoryId.HasValue)
            {
                postQuery = postQuery.Where(p => p.CategoryId == categoryId.Value);
            }
             var posts = postQuery.ToList();
            ViewBag.Categories = _context.Categories.ToList();
            return View(posts);
        }
        [HttpGet]
        
        public async Task<IActionResult> Detail(int id)
        {
            if (id == null)
            {
                return NotFound(); 
            }
            var post = _context.Posts.Include(p => p.Category)
                .FirstOrDefault(p => p.Id == id);
                 if (post==null)
            {
                return NotFound();
            }
            return View(post);
                
                }

        [HttpGet]

        public IActionResult  Create()
        {
            var postViewModel = new PostViewModel();
            postViewModel.Categories = _context.Categories.Select(c => new SelectListItem {
            Value = c.Id.ToString(),
            Text = c.Name
            }
            ).ToList();
            return View(postViewModel);
        }
        [HttpPost]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> Create(PostViewModel postViewModel)
        {
            if (ModelState.IsValid)
            {
                var inputFileExtension = Path.GetExtension(postViewModel.FeatureImage.FileName).ToLower();
                bool isAllowed = _allowedExtensions.Contains(inputFileExtension);

                if (!isAllowed)
                {
                    ModelState.AddModelError("", "Invalid Image Format .Allowed Format are.jpg .jpeg .png");
                    return View(postViewModel);
                }
                postViewModel.post.FeatureImagePath= await UploadFiletoFolder(postViewModel.FeatureImage);
                _context.Posts.Add(postViewModel.post);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            postViewModel = new PostViewModel();
            postViewModel.Categories = _context.Categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }
            ).ToList();
            return View(postViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(EditPostViewModel editviewmodel)
        {
            if (!ModelState.IsValid)
            {
                return View(editviewmodel);
            }
            var postFromDb = await _context.Posts.AsNoTracking().FirstOrDefaultAsync
                (p => p.Id == editviewmodel.post.Id);

            if(postFromDb == null)
            {
                return NotFound();
            }
            if(editviewmodel.FeatureImage != null)
            {
                var inputFileExtension = Path.GetExtension(editviewmodel.FeatureImage.FileName).ToLower();
                bool isAllowed = _allowedExtensions.Contains(inputFileExtension);

                if (!isAllowed)
                {
                    ModelState.AddModelError("", "Invalid Image Format .Allowed Format are.jpg .jpeg .png");
                    return View(editviewmodel);
                }
                string existingFilePath = Path.Combine(_webHostEnvironment.WebRootPath,
                    "Images",Path.GetFileName(postFromDb.FeatureImagePath));
                if (System.IO.File.Exists(existingFilePath))
                {
                    System.IO.File.Delete(existingFilePath);
                }
                editviewmodel.post.FeatureImagePath = await UploadFiletoFolder(editviewmodel.FeatureImage);
            }
            else {
                editviewmodel.post.FeatureImagePath = postFromDb.FeatureImagePath;
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var postFromDb = await _context.Posts.FirstOrDefaultAsync(p => p.Id ==  id);
            if (postFromDb == null)
            {
                return NotFound();
            }
            EditPostViewModel editViewModel = new EditPostViewModel
            {
                // Map properties from postFromDb as needed
                post = postFromDb,
                Categories = _context.Categories.Select(c => new SelectListItem
                {

                    Value = c.Id.ToString(),
                    Text = c.Name

                }
            ).ToList()
            };
            return View(editViewModel);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id) {
            var postFromDb = await _context.Posts.FirstOrDefaultAsync(p => p.Id == id);
            {
                if (postFromDb == null)
                {
                    return NotFound();
                }
                return View(postFromDb);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ifDeleteConfirm(int id)
        {
            var postFromDb = await _context.Posts.FirstOrDefaultAsync(p => p.Id == id);
            {
                if (string.IsNullOrEmpty(postFromDb.FeatureImagePath))
                {
                    var existingFilePath = Path.Combine(_webHostEnvironment.WebRootPath,
                        "Images", Path.GetFileName(postFromDb.FeatureImagePath));
                    if (System.IO.File.Exists(existingFilePath))
                    {
                        System.IO.File.Delete(existingFilePath);
                    }
                }
                _context.Posts.Remove(postFromDb);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
        }
        [Authorize]
        public JsonResult AddComment([FromBody] Comment commennt)
        {
            commennt.CommentData = DateTime.Now;
            _context.Comments.Add(commennt);
            _context.SaveChanges();
            return Json(new
            {
                username = commennt.UserName,
                content = commennt.Content,
                CommentData = commennt.CommentData
            }

                );
        }
        [HttpPost]
        private async Task<string> UploadFiletoFolder(IFormFile file)
        {
            var inputFileExtension = Path.GetExtension(file.FileName);
            var fileName = Guid.NewGuid().ToString();
            var wwwRootPath = _webHostEnvironment.WebRootPath;
            var imagesFolderPath = Path.Combine(wwwRootPath, "images");

            if (!Directory.Exists(imagesFolderPath)) 
            {
                Directory.CreateDirectory(imagesFolderPath);
            }
            var filepath = Path.Combine(imagesFolderPath, fileName);
            try
            {
                await using (var filestream = new FileStream(filepath,FileMode.Create))
                {
                    await file.CopyToAsync(filestream);
                }
            }
            catch (Exception ex)
            {
                return "Error Uploading Images:" + ex.Message;  
            }
            return "/images/"+fileName;

        }
    }
}
