using Lesson9_Online_Store_Domain.Entities.Concretes;

namespace Lesson9_Online_Store_DataAccess.Repositories.Abstracts;

public interface ICategoryRepository : IGenericRepository<Category> 
{
    Task<IEnumerable<Category>> GetCategoriesWithProducts();
    Task<Category?> GetCategoryByIdWithProducts(int id);
}
