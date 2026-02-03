using Microsoft.AspNetCore.Mvc;
using WebApplication5.Entities;
using WebApplication5.Repositories.Absract;
using WebApplication5.Repositories.Concretes;

namespace WebApplication5.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;

        public OrderController(IProductRepository productRepository, IOrderRepository orderRepository)
        {
            _productRepository = productRepository;
            _orderRepository = orderRepository;
        }

        public IActionResult NotFound()
        {
            return View();
        }

        //***************************** GET ALL ********************************//
        public async Task<IActionResult> GetAllOrders() => View(await _orderRepository.GetAllOrdersWithProduct());

        //*************************** GET BY ID *******************************//

        [HttpGet]
        public IActionResult GetOrderById() => View();

        [HttpPost]
        public async Task<IActionResult> GetOrderById(int id) => View(await _orderRepository.GetOrderByIdWithProducts(id));


        //**************************** ADD ORDER *******************************//
        [HttpGet]
        public async Task<IActionResult> AddOrder()
        {
            ViewBag.Products = await _productRepository.GetAllAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddOrder(Order order)
        {
            if (!ModelState.IsValid) {
                ViewBag.Products = await _productRepository.GetAllAsync();
                return View(order);
            }
            await _orderRepository.AddAsync(order);
            return RedirectToAction("GetAllOrders");
        }

        //**************************** DELETE **************************************//
        [HttpGet]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var existOrder = await _orderRepository.GetByIdAsync(id);
            if(existOrder == null){
                return RedirectToAction("NotFound");
            }
            await _orderRepository.DeleteAsnyc(id);
            return RedirectToAction("GetAllOrders");
        }

        //**************************** EDIT **************************************//
        [HttpGet]
        public async Task<IActionResult> EditOrder(int id)
        {
            var existOrder = await _orderRepository.GetByIdAsync(id);
            if (existOrder== null)
                return RedirectToAction("NotFound");

            ViewBag.Products =await _productRepository.GetAllAsync();
            return View(existOrder);
        }

        [HttpPost]
        public async Task<IActionResult> EditOrder(Order order, int[] selectedProductIds)
        {
            if (!ModelState.IsValid)
                return View(order);

            var existOrder = await _orderRepository.GetByIdAsync(order.Id);
            if (existOrder == null)
                return RedirectToAction("NotFound");

            existOrder.Products = new List<Product>();
            foreach (var id in selectedProductIds)
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product != null)
                    existOrder.Products.Add(product);
            }

            existOrder.OrderDate = order.OrderDate;

            await _orderRepository.UpdateAsync(existOrder);
            return RedirectToAction("GetAllOrders");
        }


    }
}
