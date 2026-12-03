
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





        public ProductController(IProductServices productServices, ICategoryServices categoryServices,IProductImageRepository productImageRepository, IWebHostEnvironment hostingEnvironment, IProductRepository productRepository)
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

                List<ProductImage> productImages = new List<ProductImage>();

                if (multifile == null)
                {
                    TempData["Success"] = "Please select a file.";

                    return View();
                }

                // Path.Combine(_hostingEnvironment.WebRootPath) =
                // Using to access "wwwroot"folder 

                string wwwrootfolder = _hostingEnvironment.WebRootPath;

                //Ensure folder exists


                //if (!Directory.Exists())
                //{
                //    Directory.CreateDirectory(uploadsFolder);
                //}

                // Path.GetExtension(file.FileName)  =  Help to pick up the file Extention(eg: ,jpeg,.ppt ) 

                // Guid.NewGuid().ToString() = using to create a  global unique file name 

                if (multifile != null)

                    foreach (var filename in multifile)
                    {
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(filename.FileName);

                        string Accessfolder = Path.Combine(wwwrootfolder, @"Image\ProductImages");

                        using (var filestream = new FileStream(Path.Combine(Accessfolder, fileName), FileMode.Create))
                        {
                            filestream.CopyTo(filestream);
                        }
                        //Problem statement = how to save product & productimage in one go while creating New product - we can save product first then get the product id and then save the product image with product id

                        // don't need this anymore - product.ImageUrl = @"Image\ProductImagese" + filename; instead of saving file in the ImageUrl saving into ProductImage table
                        //productImages.Add(new ProductImage { ImageUrl = @"Image\ProductImages" + fileName });

                        var Pimage = new ProductImage(); // creating a new object of ProductImage class to save the product image into ProductImage table
                        {
                            Pimage.ProductImageUrl = @"Image\ProductImages" + fileName; //Save the file path into ProductImage table

                            productImages.Add(Pimage); //Save the product image into productImages list to save into ProductImage table


                        };

                        
                        product.ProductImages = productImages;

                    }





                // save file inside wwwroot/Product folder

                //string filePath = Path.Combine(uploadsFolder, fileName);


                //using (var stream = new FileStream(filePath, FileMode.Create))
                //{
                //    await image.CopyToAsync(stream);
                //}

                // TempData["Success"] = $"File uploaded successfully: /Product/{image}";

                // Save file name to Db

                // product.ImageUrl = fileName;

                //MOdelState is using to validate the properties 

                ModelState.Remove("category"); //not vaildating the category because we are not passing the category object from view to controller so we need to remove the category from modelstate validation

                ModelState.Remove("ImageUrl");
                
                ModelState.Remove("Categories");

                if (ModelState.IsValid) // checking the modelState is valid or not if valid then save the product into database
                {
                    var res = await _productServices.Addproduct(product);


                    TempData["Success"] = "Added successfully";

                    

                }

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
            var CategoryList = await _categoryServices.GetAllcategory();

            IEnumerable<SelectListItem> categoryName = CategoryList.Select(x => new SelectListItem
            {
                Text = x.CategoryName,
                Value = x.CategoryId.ToString()

            });

            ViewData["CategoryNames"] = categoryName;

                         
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

            return RedirectToAction("GetAllproduct");

        }




    }



}
