using Microsoft.AspNetCore.Mvc;
using REPO_GENERICMETHOD.Controllers.IService;
using REPO_GENERICMETHOD.DAL.Iinterfaces;
using REPO_GENERICMETHOD.DAL.IRepositories;
using REPO_GENERICMETHOD.Models;

namespace REPO_GENERICMETHOD.Controllers
{
    public class ProductController : Controller
    {
        
        private readonly ApplicationDbcontext _applicationDbcontext;
        private readonly IProductServices _productServices;



        public ProductController(IProductServices productServices)
            {
            _productServices = productServices;
            
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProduct()
        {
            var res = await _productServices.GetAllproduct();

            return View(res);
        }

        [HttpGet]
        //public async Task <JsonResult>  GetallProduct1()
        //{
        //    JqueryDatatablePara para = new JqueryDatatablePara();

        //    para.search = "Gri";
            
        //    para.sortcolumn = "Name";
        //    para.sortorder = "asc";

        //    var res = await _categoryServices.GetAllcategory();
        //    if (!string.IsNullOrEmpty(para.search))
        //    {
        //        var result = res.Where(x => x.Name.ToLower().Contains(para.search.ToLower())
        //    || x.Description.ToLower().Contains(para.search.ToLower())).ToList();


        //    }
        //    if (!string.IsNullOrEmpty(para.sortcolumn))
        //    {
        //        if (para.sortcolumn == "Name")
        //        {
        //            var result1 = para.sortorder == "asc" ? res.OrderBy(x => x.Name).ToList()
        //            : res.OrderByDescending(x => x.Name).ToList();
        //        }
        //    }
        //    else if(para.sortcolumn=="description")
        //    {
        //        var result2 = para.sortorder == "asc" ? res.OrderBy(x => x.Description).ToList()
        //            : res.OrderByDescending(x => x.Description).ToList();
        //    }
        //        return null;

            

           


        //}
        [HttpGet]
        public async Task<IActionResult> ADD_Product()
        {
            

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ADD_Product(Product product)
        {
            try
            {
                var res = await _productServices.Addproduct(product);
                
                TempData["Success"] = "Added successfully"; 
                
                return RedirectToAction("GetAllproduct");

            }

            catch 
            (Exception ex) 
            {
                TempData["error"] = "Duplicate Name found";

                return RedirectToAction("GetAllproduct");


            }
           
            
        }
        [HttpGet]

        public async Task <IActionResult> Updateproduct(int id)
        {
            var res = await _productServices.GetProductByID(id);
            
            return View(res);
        }
       
        [HttpPost]

        public async Task<IActionResult> Updateproduct(Product product) 
        { 

     
            var res1 = _productServices.Updateproduct(product);

            return RedirectToAction("GetAllproduct");
        }
        [HttpGet]

        public async Task<IActionResult> DetailsofProduct(int id)
        {
            var res1 = await _productServices.GetProductByID(id);

            return View(res1);

        }
        [HttpGet]
        public async Task < IActionResult>  DeleteCAtegory(int id)
        {
            var res = await _productServices.GetProductByID(id);

            _productServices.Deleteproduct(res);
            
            TempData["Success"] = "Deleted successfully";

            return RedirectToAction("GetAllproduct");

        }




    }



}
