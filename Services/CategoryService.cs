using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ECommerceDapperApp.Models;
public interface ICategoryService
{
 Task<int> CreateCategoryAsync(string name, string? description);
 Task<IEnumerable<Category>> GetAllCategoriesAsync();
}
public class CategoryService : ICategoryService
{
 private readonly ICategoryRepository _categoryRepository;
 public CategoryService(ICategoryRepository categoryRepository) =>
_categoryRepository = categoryRepository;
 public async Task<int> CreateCategoryAsync(string name, string? description)
 {
 if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Category name is required.");
 return await _categoryRepository.CreateCategoryAsync(new Category { Name =
name, Description = description });
 }
 public async Task<IEnumerable<Category>> GetAllCategoriesAsync() => await
_categoryRepository.GetAllCategoriesAsync();
}