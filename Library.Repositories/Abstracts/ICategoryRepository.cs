using Library.Entities;

namespace Library.Repositories.Abstracts;

public interface ICategoryRepository : IRepositoryBase<Category>
{
    Task<IEnumerable<Category>> RGetCategoriesAsync(bool trackChanges);
    Task<Category> RGetOneAsync(int id, bool trackChanges);
    void RCreateCategory(Category Category);
    void RUpdateCategory(Category Category);
    void RDeleteCategory(Category Category);
}