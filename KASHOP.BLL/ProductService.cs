using Azure.Core;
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
    public class ProductService : IProductService
    {
        private readonly IFileService _fileService;
        private readonly IGenericRepository<Product> _productRepository;
        private readonly IGenericRepository<Category> _categoryRepository;
        public ProductService(IFileService fileService, IGenericRepository<Product> productRepository, IGenericRepository<Category> categoryRepository)
        {
            _fileService = fileService;
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }
        public async Task<Result<bool>> CreateAsync(ProductRequest product, CancellationToken cancellationToken = default)
        {
            if (!AreTranslationsValid(product.Translations)) return Result<bool>.Validation(["Invalid translations: Ensure all supported languages are included and there are no duplicates."]);
            if (!await CategoryExitAsync(product.CategoryId, cancellationToken)) return Result<bool>.NotFound(["Category not found"]);
            if (product.Image is null) return Result<bool>.Validation(["Image file is required"]);
            var imageName = await _fileService.UploadFileAsync(product.Image, cancellationToken);
            if (imageName == null) return Result<bool>.Validation(["image must be a .jpg,.png,.jpng file and less than 2MB"]);

            var newProduct = product.Adapt<Product>();
            newProduct.Image = imageName;
            try
            {
                await _productRepository.CreateAsync(newProduct, cancellationToken);
            }
            catch
            {
                _fileService.DeleteFile(imageName);
                throw;
            }

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.GetOneAsync(filter: c => c.Id == id, cancellationToken: cancellationToken);
            if (product == null) return Result<bool>.NotFound(["Product not found"]);
            var imageName = product.Image;
            await _productRepository.RemoveAsync(product, cancellationToken);
            _fileService.DeleteFile(imageName);
            return Result<bool>.Success(true);
        }

        public async Task<Result<ProductResponse?>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.GetOneAsync(filter: p => p.Id == id, includes: [p => p.Category.Translations], cancellationToken: cancellationToken);
            if (product == null) return Result<ProductResponse>.NotFound(["Product not found"]);
            return Result<ProductResponse?>.Success(product.Adapt<ProductResponse>());
        }




        public async Task<Result<bool>> UpdateAsync(
            int id,
            ProductRequest product,
            CancellationToken cancellationToken = default)
        {
            // 1. Validate translations
            if (!AreTranslationsValid(product.Translations))
                return Result<bool>.Validation(
                    ["Invalid translations: Ensure all supported languages are included and there are no duplicates."]);

            // 2. Check category
            if (!await CategoryExitAsync(product.CategoryId, cancellationToken))
                return Result<bool>.NotFound(["Category not found"]);

            // 3. Get existing product
            var existingProduct = await _productRepository.GetOneAsync(
                filter: c => c.Id == id,
                includes: [c => c.Translations],
                tracked: true,
                cancellationToken: cancellationToken
            );

            if (existingProduct == null)
                return Result<bool>.NotFound(["Product not found"]);

            // 4. Check duplicate product names BEFORE uploading image
            var names = product.Translations
                .Select(t => t.Name.ToLower())
                .ToList();

            var duplicateProduct = await _productRepository.GetOneAsync(
                filter: c => c.Id != id &&
                             c.Translations.Any(t => names.Contains(t.Name.ToLower())),
                cancellationToken: cancellationToken
            );

            if (duplicateProduct != null)
                return Result<bool>.Conflict(["Duplicate product name found"]);

            // 5. Store old and new image names
            string? oldImageName = null;
            string? newImageName = null;

            // 6. Upload new image if provided
            if (product.Image != null)
            {
                oldImageName = existingProduct.Image;

                newImageName = await _fileService.UploadFileAsync(
                    product.Image, cancellationToken);

                if (newImageName == null)
                    return Result<bool>.Validation(
                        ["Image must be a .jpg, .png, .jpeg file and less than 2MB"]);

                existingProduct.Image = newImageName;
            }

            // 7. Update product properties
            existingProduct.Price = product.Price;
            existingProduct.Quantity = product.Quantity;
            existingProduct.Discount = product.Discount;
            existingProduct.CategoryId = product.CategoryId;

            // 8. Update translations
            foreach (var translation in product.Translations)
            {
                var existingTranslation = existingProduct.Translations
                    .FirstOrDefault(t => t.Language == translation.Language);

                if (existingTranslation != null)
                {
                    existingTranslation.Name = translation.Name;
                }
                else
                {
                    existingProduct.Translations.Add(new ProductTranslation
                    {
                        Name = translation.Name,
                        Language = translation.Language
                    });
                }
            }

            // 9. Save changes and handle images
            try
            {
                await _productRepository.UpdateAsync(
                    existingProduct, cancellationToken);

                // Delete old image ONLY after successful update
                if (oldImageName != null)
                {
                    _fileService.DeleteFile(oldImageName);
                }

                return Result<bool>.Success(true);
            }
            catch
            {
                // Delete new image if database update fails
                if (newImageName != null)
                {
                    _fileService.DeleteFile(newImageName);
                }

                throw;
            }
        }

        public async Task<Result<List<ProductResponse>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var products = await _productRepository.GetAsync(includes: [c => c.Translations], cancellationToken: cancellationToken);
            return Result<List<ProductResponse>>.Success(products.Adapt<List<ProductResponse>>());
        }
        public static bool AreTranslationsValid(List<ProductTranslationRequest> translations)
        {
            var languages = translations.Select(t => t.Language).ToList();
            if (languages.Distinct().Count() != languages.Count) return false; // Check for duplicate languages

            return languages.Count == SupportedLanguges.Languages.Length
                && languages.All(lang => SupportedLanguges.Languages.Contains(lang));
        }
        private async Task<bool> CategoryExitAsync(int categoryId, CancellationToken cancellationToken = default)
        {
            var category = await _categoryRepository.GetOneAsync(filter: c => c.Id == categoryId, cancellationToken: cancellationToken);
            return category != null;
        }
    }
}
