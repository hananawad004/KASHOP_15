using KASHOP.BLL.common;
using KASHOP.BLL.Settings;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repositories;
using Mapster;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL
{
    public class CategoryService : ICategoryService
    {

        private readonly IUnitofWork _unitofWork;
        public CategoryService(IUnitofWork unitofWork)
        {
            _unitofWork = unitofWork;

        }

         public async Task<Result<bool>> CreateAsync(CategoryRequest category, CancellationToken cancellationToken = default)
        {
            if (!AreTranslationsValid(category.Translations)) return Result<bool>.Validation(["Invalid translations: Ensure all supported languages are included and there are no duplicates."]);
            var names = category.Translations.Select(t => t.Name).ToList();

            var existing = await _unitofWork.Categories.GetOneAsync(
               filter: c=>c.Translations.Any(t => names.Contains(t.Name.ToLower())));

            if(existing != null) return Result<bool>.Conflict(["Category with the same translation already exists."]);

            var newCategory=category.Adapt<Category>();
            await _unitofWork.Categories.CreateAsync(newCategory, cancellationToken);
            await _unitofWork.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }

         public async Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var category = await _unitofWork.Categories.GetOneAsync(filter: c => c.Id == id, cancellationToken: cancellationToken);
            if (category == null) return Result<bool>.NotFound(["Category not found"]);
            var hasProducts = await _unitofWork.Categories.GetOneAsync(filter: c => c.Id == id && c.Products.Any(), cancellationToken: cancellationToken);
            if (hasProducts != null) return Result<bool>.Validation(["Category has associated products"]);
             _unitofWork.Categories.Remove(category);
            await _unitofWork.SaveChangesAsync(cancellationToken);
            return  Result<bool>.Success(true);
        }

        public async Task<Result<CategoryResponse?>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var category = await _unitofWork.Categories.GetOneAsync(filter: c => c.Id == id, includes: [c=>c.Translations], cancellationToken: cancellationToken);
            if (category == null) return Result<CategoryResponse>.NotFound(["Category not found"]);
            return Result<CategoryResponse?>.Success(category.Adapt<CategoryResponse>());
        }



        public async Task<Result<bool>> UpdateAsync(int id,CategoryRequest category,CancellationToken cancellationToken = default)
         {
            if (!AreTranslationsValid(category.Translations)) return Result<bool>.Validation(["Invalid translations: Ensure all supported languages are included and there are no duplicates."]);
            var existingCategory = await _unitofWork.Categories.GetOneAsync(
                filter: c => c.Id == id,
                includes: [c => c.Translations],
                tracked: true,
                cancellationToken: cancellationToken
            );

            if (existingCategory == null)
                return Result<bool>.NotFound(["Category not found"]);
            var names = category.Translations.Select(t => t.Name.ToLower()).ToList();
            var duplicateCategory = await _unitofWork.Categories.GetOneAsync(
                filter: c => c.Id != id && c.Translations.Any(t => names.Contains(t.Name.ToLower())),
                cancellationToken: cancellationToken
            );
            if (duplicateCategory != null)
                return Result<bool>.Conflict(["Duplicate category name found"]);

            // Update category properties
            existingCategory.Status = category.Status;
    
            // Update translations
            foreach (var translation in category.Translations)
            {
                var existingTranslation = existingCategory.Translations
                    .FirstOrDefault(t => t.Language == translation.Language);

                if (existingTranslation != null)
                {
                    // Update existing translation
                    existingTranslation.Name = translation.Name;
                }
                else
                {
                    // Add new translation
                    existingCategory.Translations.Add(new CategoryTranslation
                    {
                        Name = translation.Name,
                        Language = translation.Language
                    });
                }
            }

            _unitofWork.Categories.Update(
                existingCategory);
            await _unitofWork.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
        public async Task<Result<List<CategoryResponse>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var categories = await _unitofWork.Categories.GetAsync(includes: [c => c.Translations], cancellationToken: cancellationToken);
            return Result<List<CategoryResponse>>.Success(categories.Adapt<List<CategoryResponse>>());
        }

        public static bool AreTranslationsValid(List<CategoryTranslationRequest> translations)
        {
            var languages = translations.Select(t => t.Language).ToList();
            if (languages.Distinct().Count() != languages.Count) return false; // Check for duplicate languages

            return languages.Count == SupportedLanguges.Languages.Length 
                && languages.All(lang => SupportedLanguges.Languages.Contains(lang));
        }

       
    }
}
