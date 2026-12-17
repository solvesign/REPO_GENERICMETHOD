
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using REPO_GENERICMETHOD.Controllers.IService;
using REPO_GENERICMETHOD.DAL.Iinterfaces;
using REPO_GENERICMETHOD.DAL.IRepositories;
using REPO_GENERICMETHOD.Models;
using System.ComponentModel.DataAnnotations;
using System.IO;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;


namespace REPO_GENERICMETHOD.Controllers
{
    public class ProductController : Controller
    {


        private readonly IProductServices _productServices;
        private readonly ICategoryServices _categoryServices;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IProductRepository _productRepository;
        private readonly IProductImageRepository _productImageRepository;






        public ProductController(IProductServices productServices, ICategoryServices categoryServices, IProductImageRepository productImageRepository, IWebHostEnvironment hostingEnvironment, IProductRepository productRepository)
        {
            _productServices = productServices;
            _categoryServices = categoryServices;
            _hostingEnvironment = hostingEnvironment;
            _productRepository = productRepository;
            _productImageRepository = productImageRepository;

        }

        [HttpGet]
        public async Task<IActionResult> GetAllProduct()
        {

            var res = await _productRepository.GetAllproduct();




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
            var CategoryList = await _categoryServices.GetAllcategory();

            IEnumerable<SelectListItem> categoryName = CategoryList.Select(x => new SelectListItem
            {
                Text = x.CategoryName,
                Value = x.CategoryId.ToString()

            });

            ViewData["CategoryNames"] = categoryName;


            return View();
        }


        [HttpPost]
        public async Task<IActionResult> ADD_Product(Product product, IEnumerable<IFormFile>? multifile)
        {

            try
            {
                //ModelState is using to validate the properties 

                ModelState.Remove("category"); //not vaildating the category because we are not passing the category object from view to controller so we need to remove the category from modelstate validation

                ModelState.Remove("ImageUrl");

                ModelState.Remove("Categories");

                if (ModelState.IsValid) // checking the modelState is valid or not if valid then save the product into database
                {
                    List<ProductImage> productImages1 = new List<ProductImage>();
                   
                    string wwwrootfolder = _hostingEnvironment.WebRootPath;

                    foreach (var filename in multifile)
                    {
                        string NewFileName = Guid.NewGuid().ToString() + Path.GetExtension(filename.FileName);

                        string Accessfolder = Path.Combine(wwwrootfolder, @"Image\ProductImages");

                        using (var filestream1 = new FileStream(Path.Combine(Accessfolder, NewFileName), FileMode.Create))
                        {
                            filestream1.CopyTo(filestream1);
                        }
                    
                        var Pimage = new ProductImage(); // creating a new object of ProductImage class to save the product image into ProductImage table

                        Pimage.ProductImageUrl = @"Image\ProductImages" + NewFileName; //Save the file path into ProductImage table

                        productImages1.Add(Pimage); //Save the product image into productImages list to save into ProductImage table

                        //Save the product image into product object to save into Product table

                        product.ImageUrl = @"Image\ProductImages" + NewFileName;
                    }
                    
                    var res = await _productServices.Addproduct(product);
                    
                     TempData["Success"] = "Added successfully";


                    return RedirectToAction("GetAllproduct");




                }

            }

            catch
            (Exception ex)
            {
                TempData["error"] = "Duplicate Name found";

                return RedirectToAction("GetAllproduct");
            }










            // Path.Combine(_hostingEnvironment.WebRootPath) =
            // Using to access "wwwroot"folder 



            //Ensure folder exists


            //if (!Directory.Exists())
            //{
            //    Directory.CreateDirectory(uploadsFolder);
            //}

            // Path.GetExtension(file.FileName)  =  Help to pick up the file Extention(eg: ,jpeg,.ppt ) 

            // Guid.NewGuid().ToString() = using to create a  global unique file name 






            return RedirectToAction("GetAllproduct");

        }
                  
            

        [HttpGet]
        
        //Image loading is not working while editing 
        public async Task <IActionResult> Updateproduct(int id)
        {
            var res = await _productServices.GetProductByID(id);

            return View(res);
                
        }
       
        [HttpPost]

        public async Task<IActionResult> Updateproduct(Product product) 
        { 

     
            var result = await _productServices.Updateproduct(product);

            return RedirectToAction("GetAllproduct");
        }
        [HttpGet]

        public async Task<IActionResult> DetailsofProduct(int id)
        {
            var res1 = await _productServices.GetProductByID(id);

            return View(res1);

        }
        [HttpGet]
        public async Task < IActionResult>  DeleteProduct(int id)
        {
            var res = await _productServices.GetProductByID(id);

            _productServices.Deleteproduct(res);
            
            TempData["Success"] = "Deleted successfully";

            return RedirectToAction("GetAllproduct");`

        }




    }



}
