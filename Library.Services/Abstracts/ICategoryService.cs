using Library.Entities.DTO;

namespace Library.Services.Abstracts;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> SGetCategoriesAsync(bool trackChanges);
    Task<CategoryDto> SGetCategoryAsync(int id, bool trackChanges);
    Task<CategoryDto> SCreateCategoryAsync(CategoryCreateDto Category);
    Task SUpdateCategory(int id, CategoryUpdateDto Category, bool trackChanges);
    Task SDeleteCategory(int id, bool trackChanges);
}