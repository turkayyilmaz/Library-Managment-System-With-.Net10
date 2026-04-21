using AutoMapper;
using Library.Entities;
using Library.Entities.DTO;
using Library.Repositories.Abstracts;
using Library.Services.Abstracts;

namespace Library.Services.Concretes;

public class CategoryService : ICategoryService
{
    private readonly IRepositoryManager _repoManager;
    private readonly IMapper _mapper;
    public CategoryService(IRepositoryManager repoManager, IMapper mapper)
    {
        _repoManager = repoManager;
        _mapper = mapper;
    }
    public async Task<IEnumerable<CategoryDto>> SGetCategoriesAsync(bool trackChanges)
    {
        return _mapper.Map<IEnumerable<CategoryDto>>(await _repoManager.Category.RGetCategoriesAsync(trackChanges));
    }
    public async Task<CategoryDto> SGetCategoryAsync(int id, bool trackChanges)
    {
        var category = await _repoManager.Category.RGetOneAsync(id, false);
        if (category is null)
            throw new ArgumentNullException($"{id} numaralı kategori bulunamadı.");
        return _mapper.Map<CategoryDto>(category);    
    }
    public async Task<CategoryDto> SCreateCategoryAsync(CategoryCreateDto Category)
    {
        var entity = _mapper.Map<Category>(Category);
        _repoManager.Category.RCreateCategory(entity);
        await _repoManager.RSaveAsync();
        return _mapper.Map<CategoryDto>(entity);
    }
    public async Task SDeleteCategory(int id, bool trackChanges)
    {
        var category = await _repoManager.Category.RGetOneAsync(id, trackChanges);
        _repoManager.Category.RDeleteCategory(category);
        await _repoManager.RSaveAsync();
    }
    public async Task SUpdateCategory(int id, CategoryUpdateDto Category, bool trackChanges)
    {
        if (Category is null)
            throw new ArgumentNullException("Güncellenmiş kategori içeriği boş.");
        var updateCategory = await _repoManager.Category.RGetOneAsync(id, trackChanges);
        if (updateCategory is null)
            throw new ArgumentNullException($"{id} numaralı kategori bulunamadı.");    
        _mapper.Map(Category, updateCategory);
        _repoManager.Category.RUpdateCategory(updateCategory);
        await _repoManager.RSaveAsync();    
    }
}