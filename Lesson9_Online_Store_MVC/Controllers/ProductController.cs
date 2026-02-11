using Lesson9_Online_Store_DataAccess.Repositories.Abstracts;
using Lesson9_Online_Store_Domain.Entities.Concretes;
using Microsoft.AspNetCore.Mvc;

namespace Lesson9_Online_Store_MVC.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductController(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }
        //get all
        public async Task<IActionResult> GetAllProducts() => View(await _productRepository.GetProductsWithCategory());
        //get by id
        [HttpGet]
        public async Task<IActionResult> GetProductById() => View();
        [HttpGet("Product/Details/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            if (id <= 0) return RedirectToAction("GetAllProducts");

            var product = await _productRepository.GetProductByIdWithCategory(id);

            if (product == null)
            {
                return View("NotFound");
            }

            return View(product);
        }
        //add product
        [HttpGet]
        public async Task<IActionResult> AddProduct()
        {
            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddProduct(Product product)
        {
            // Category obyektini yoxlamadan çıxarırıq
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                await _productRepository.AddAsync(product);
                return RedirectToAction("GetAllProducts");
            }

            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            return View(product);
        }
        //delete product
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product != null)
            {
                await _productRepository.DeleteAsnyc(id);
                return RedirectToAction("GetAllProducts");
            }
            return View("NotFound");
        }
        //update product
        [HttpGet]
        public async Task<IActionResult> UpdateProduct(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product != null)
            {
                ViewBag.Categories = await _categoryRepository.GetAllAsync();
                return View(product);
            }
            return View("NotFound");
        }
        [HttpPost]
        public async Task<IActionResult> UpdateProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                await _productRepository.UpdateAsync(product);
                return RedirectToAction("GetAllProducts");
            }
            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            return View(product);
        }
    }
}
