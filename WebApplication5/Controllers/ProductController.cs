using Microsoft.AspNetCore.Mvc;
using WebApplication5.Entities;
using WebApplication5.Repositories.Absract;
using WebApplication5.Repositories.Concretes;

namespace WebApplication5.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductController(IProductRepository productRepository,ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        //************************ GET ALL ****************************///

        public async Task<IActionResult> GetAllProducts()
        {
            var products=await _productRepository.GetAllWithCategoryAsync();
            return View(products);

        }
        //************************ ADD ****************************///

        [HttpGet]
        public async Task<IActionResult> AddProduct() {

            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(Product product)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories= await _categoryRepository.GetAllAsync();
                return View();
            }

            await _productRepository.AddAsync(product);
            return RedirectToAction("GetAllProducts");
        }

        //************************ DELETE ****************************///

        [HttpGet]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var existProduct = await _productRepository.GetByIdAsync(id);
            if (existProduct is null)
            {
                ViewBag.Error = "Product not found";
                return View(id);
            }
            await _productRepository.DeleteAsnyc(id);
            return RedirectToAction("GetAllProducts");

        }

        public IActionResult NotFound()
        {
            return View();
        }

        //************************ EDIT ****************************///
        [HttpGet]
        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return View("NotFound");

            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> EditProduct(Product product)
        {
            if (!ModelState.IsValid)
                return View(product);

            var existProduct=await _productRepository.GetByIdAsync(product.Id);


            existProduct.Name = product.Name;
            existProduct.Price = product.Price;
            existProduct.CategoryId = product.CategoryId;

            await _productRepository.UpdateAsync(existProduct);
            return RedirectToAction("GetAllProducts");
        }

        //************************ GET BY ID ****************************///
        [HttpGet]
        public IActionResult GetProductById() => View();

        [HttpPost]
        public async Task<IActionResult> GetProductById(int id)
        {
            return View(await _productRepository.GetProductByIdWithCategoryAsync(id));
        }
    }
}
