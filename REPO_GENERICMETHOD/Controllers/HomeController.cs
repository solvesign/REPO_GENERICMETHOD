using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.CodeModifier.CodeChange;
using Microsoft.VisualStudio.Web.CodeGeneration.Design;
using NuGet.Protocol;
using REPO_GENERICMETHOD.DAL.Iinterfaces;
using REPO_GENERICMETHOD.DTO;
using System.Diagnostics;
using System.Security.Claims;
using REPO_GENERICMETHOD.Controllers.IService;
using REPO_GENERICMETHOD.Models;
using System.Collections.Generic;

namespace RealTimeProject_Batch21.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductServices _productService;
        // private readonly ICartService _cartService;
        private readonly IUnitofWork _unitOfWork;

        public HomeController(IUnitofWork unitOfWork, ILogger<HomeController> logger, IProductServices productService) //ICartService cartService)
        {
            _logger = logger;
            _productService = productService;
            //_cartService = cartService;
            _unitOfWork = unitOfWork;
        }

        //rror is that GetAllproduct() returns a Task<IEnumerable<Product>>, which is an asynchronous operation.
        // You cannot call .ToList() directly on a Task. You must await the task to get the result first.
        // The corrected code should be:

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Requesting Weather Forecast Details...");

            IEnumerable<ProductViewModel> newproductlist = (await _productService.GetAllproduct()).ToList();

            return View(newproductlist);
        }
        public async Task<IActionResult> Details(int productid)
        {
            ShoppingCart cart = new ShoppingCart();
            cart.Product = new Product();
            
            cart.ProductId = 1;
            cart.Product.Tittle = "Sample Product";
            cart.Product.Description = "This is a sample product description.";
            cart.Product.Price = 19.99F;
            cart.count = 1;
            return View(cart);
        }
    }
}
