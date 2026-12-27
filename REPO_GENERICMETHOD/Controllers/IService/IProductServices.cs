using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Update.Internal;
using REPO_GENERICMETHOD.DTO;
using REPO_GENERICMETHOD.Models;

namespace REPO_GENERICMETHOD.Controllers.IService
{
    public interface IProductServices
    {
        Task <IEnumerable<ProductViewModel>> GetAllproduct();
          bool Deleteproduct(Product product);
        Task <bool> Addproduct(Product product);

        Task  <Product> GetProductByID(int Id);

       Task<bool> Updateproduct(Product product);

    }
}
