using Library.Entities;
using Library.Repositories.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories.Concretes;

public class CategoryRepository : RepositoryBase<Category>, ICategoryRepository
{
    public CategoryRepository(DataContext context) : base(context)
    {
    }
    public async Task<IEnumerable<Category>> RGetCategoriesAsync(bool trackChanges)
    {
        return await FindAll(trackChanges).ToListAsync();
    }
    public async Task<Category> RGetOneAsync(int id, bool trackChanges)
    {
        return await FindByCondition(x => x.Id == id, trackChanges).FirstOrDefaultAsync();
    }
    public void RCreateCategory(Category Category)
    {
        Create(Category);
    }
    public void RDeleteCategory(Category Category)
    {
        Remove(Category);
    }
    public void RUpdateCategory(Category Category)
    {
        Update(Category);
    }
}