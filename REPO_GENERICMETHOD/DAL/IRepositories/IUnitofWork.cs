namespace REPO_GENERICMETHOD.DAL.Iinterfaces
{
    public interface IUnitofWork :IDisposable
    {
        
        
        
        ICategoryRepository _categoryRepository { get; }
        IProductRepository _productRepository { get; }
        int Save();

    }

    
}
