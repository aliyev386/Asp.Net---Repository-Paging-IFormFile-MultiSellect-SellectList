using Lesson9_Online_Store_DataAccess.Contexts;
using Lesson9_Online_Store_Domain.Entities.Concretes;
using Lesson9_Online_Store_DataAccess.Repositories.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace Lesson9_Online_Store_DataAccess.Repositories.Concrete;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    private readonly AppDbContext _context;
    public CategoryRepository(AppDbContext appDbContext) : base(appDbContext)
    {
        _context = appDbContext;
    }

    public async Task<IEnumerable<Category>> GetCategoriesWithProducts()
    {
        return await _context.Categories
            .Include(c => c.Products)
            .ToListAsync();
    }

    public async Task<Category?> GetCategoryByIdWithProducts(int id)
    {
        return await _context.Categories
             .Include(c => c.Products)
             .FirstOrDefaultAsync(c => c.Id == id);
    }
}