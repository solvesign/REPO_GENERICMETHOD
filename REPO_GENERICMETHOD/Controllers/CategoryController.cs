using Microsoft.AspNetCore.Mvc;
using REPO_GENERICMETHOD.Controllers.IService;
using REPO_GENERICMETHOD.DAL.IRepositories;
using REPO_GENERICMETHOD.Models;

namespace REPO_GENERICMETHOD.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryServices _categoryServices;
        private readonly ApplicationDbcontext _applicationDbcontext;

        

        public CategoryController(ICategoryServices categoryServices, ApplicationDbcontext applicationDbcontext)
        {
            _categoryServices = categoryServices;
            _applicationDbcontext = applicationDbcontext;
        }

        [HttpGet]
        public async Task<IActionResult> GetallCategory()
        {
            var res = await _categoryServices.GetAllcategory();

            return View(res);
        }

        //[HttpGet]
        //public async Task <JsonResult>  GetallCategory1()
        //{
        //    JqueryDatatablePara para = new JqueryDatatablePara();

        //    para.search = "Gri";
            
        //    para.sortcolumn = "Name";
        //    para.sortorder = "asc";

        //    var res = await _categoryServices.GetAllcategory();
        //    if (!string.IsNullOrEmpty(para.search))
        //    {
        //        var result = res.Where(x => x.CategoryName.ToLower().Contains(para.search.ToLower())
        //    || x.Description.ToLower().Contains(para.search.ToLower())).ToList();


        //    }
        //    if (!string.IsNullOrEmpty(para.sortcolumn))
        //    {
        //        if (para.sortcolumn == "Name")
        //        {
        //            var result1 = para.sortorder == "asc" ? res.OrderBy(x => x.CategoryName).ToList()
        //            : res.OrderByDescending(x => x.CategoryName).ToList();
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
        public async Task<IActionResult> ADD_Category()
        {
            

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ADD_Category(Category category)
        {
            try
            {
                var res = await _categoryServices.Addcategory(category);
                
                TempData["Success"] = "Added successfully"; 
                
                return RedirectToAction("GetallCategory");

            }

            catch 
            (Exception ex) 
            {
                TempData["error"] = "Duplicate Name found";

                return RedirectToAction("GetallCategory");


            }
           
            
        }
        [HttpGet]

        public async Task <IActionResult>  Edit_Category(int id)
        {
            var res = await _categoryServices.GetcategoryByID(id);
            
            return View(res);
        }
       
        [HttpPost]

        public async Task<IActionResult> Edit_Category(Category category) 
        { 

     
            var res1 = await _categoryServices.Updatecategory(category);

            return RedirectToAction("GetallCategory");
        }
        [HttpGet]

        public async Task<IActionResult> DetailsofCategory(int id)
        {
            var res1 = await _categoryServices.GetcategoryByID(id);

            return View(res1);

        }
        [HttpGet]
        public async Task < IActionResult>  DeleteCAtegory(int id)
        {
            var res = await _categoryServices.GetcategoryByID(id);

            _categoryServices.Deletecategorys(res);
            
            TempData["Success"] = "Deleted successfully";

            return RedirectToAction("GetallCategory");

        }




    }



}
