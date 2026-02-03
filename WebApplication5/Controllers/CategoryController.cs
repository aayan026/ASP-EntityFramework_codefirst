using Microsoft.AspNetCore.Mvc;
using WebApplication5.Entities;
using WebApplication5.Repositories.Absract;

namespace WebApplication5.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IActionResult> GetAllCategory() => View(await _categoryRepository.GetAllAsync());



        [HttpGet]
        public IActionResult AddCategory() => View();

        [HttpPost]
        public async Task<IActionResult> AddCategory(Category category)
        {
            category.Products = new List<Product>();
            if (!ModelState.IsValid)
                return View();

            await _categoryRepository.AddAsync(category);
            return RedirectToAction("GetAllCategory");
        }


        [HttpGet]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var existCategory = await _categoryRepository.GetByIdAsync(id);
            if (existCategory is null)
            {
                ViewBag.Error = "Category not found";
                return View(id);
            }
            await _categoryRepository.DeleteAsnyc(id);
            return RedirectToAction("GetAllCategory");

        }

        public IActionResult NotFound()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> EditCategory(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return View("NotFound");
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> EditCategory(Category category)
        {
            if (!ModelState.IsValid)
                return View(category);

            var existCategory=await _categoryRepository.GetByIdAsync(category.Id);
            if (existCategory is null)
            {
                ViewBag.Error = "Category not found";
                return View(category);
            }
            existCategory.Name = category.Name;

            await _categoryRepository.UpdateAsync(existCategory);
            return RedirectToAction("GetAllCategory");
        }
        [HttpGet]
        public IActionResult GetCategoryById() => View();

        [HttpPost]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            return View(await _categoryRepository.GetByIdAsync(id));
        }
    }
}
