using AutoMapper;
using Inventory_Stock_and_POS.DTOs.Requests;
using Inventory_Stock_and_POS.DTOs.Responses;
using Inventory_Stock_and_POS.Helpers;
using Inventory_Stock_and_POS.Models;
using Inventory_Stock_and_POS.Repositorys.Interface;
using Inventory_Stock_and_POS.Services.Interface;

namespace Inventory_Stock_and_POS.Services;

public class CategoryService : ICategoryService 
{
    private readonly ICategoryRepository _repository;
    private readonly IMapper _mapper;

    public CategoryService(ICategoryRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<CategoryResDto>> GetByPageAsync(int pageNumber, int pageSize)
    {
        var category = await _repository.GetByPageAsync(pageNumber, pageSize);
        return new PagedResult<CategoryResDto>
        {
            PageNumber = category.PageNumber,
            PageSize = category.PageSize,
            TotalPages = category.TotalPages,
            TotalRecords = category.TotalRecords,
            Data = _mapper.Map<List<CategoryResDto>>(category.Data)

        };
    }
    public async Task<List<CategoryResDto>> GetAllCategoriesAsync()
    {
        var category = await _repository.GetAllCategoriesAsync();
        return _mapper.Map<List<CategoryResDto>>(category);
    }

    public async Task<CategoryResDto> GetCategoryAsync(int id)
    {
        var category = await _repository.GetCategoryByIdAsync(id);
        return _mapper.Map<CategoryResDto>(category);
    }

    public async Task<CategoryResDto> CreateCategoryAsync(CategoryReqDto req)
    {
        if (req == null)
        {
            throw new Exception("CategoryReqDto is null");
        }

        string saveImagePath = null;
        if (req.logoImage != null && req.logoImage.Length > 0)
        {
            var allowExtension = new[]
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };
            
            var extension = Path.GetExtension(req.logoImage.FileName).ToLowerInvariant();
            if (!allowExtension.Contains(extension))
            {
                throw new Exception("Invalid logo image extension ( only JPG, JPEG, or PNG)");
            }
            
            const long maxFileSize = 5 *  1024 * 1024;
            if (req.logoImage.Length > maxFileSize)
            {
                throw new Exception("Invalid logo image size");
            }

            var imageFolder = Path.Combine("uploads", "logeCategory");
            var uploadFolder = Path.Combine(
                Directory.GetCurrentDirectory(),"wwwroot",imageFolder
            );

            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadFolder, fileName);
            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await req.logoImage.CopyToAsync(stream);
            }

            saveImagePath = Path.Combine(imageFolder, fileName).Replace("\\", "/");
        }

        var newCategory = new Category
        {
            Name = req.Name,
            Description = req.Description,
            LogoImage = saveImagePath,
            Status = req.Status,
        };
        
        var result = await _repository.CreateCategoryAsync(newCategory);
        return _mapper.Map<CategoryResDto>(result);


    }

    public async Task<CategoryResDto> UpdateCategoryAsync(int id, CategoryReqDto req)
    {
        if (req == null)
        {
            throw new Exception("CategoryReqDto is null");
        }

        var existingCategory = await _repository.GetCategoryByIdAsync(id);
        if (existingCategory == null)
        {
            throw new Exception("Category not found");
        }

        var oldLogoImage = existingCategory.LogoImage;
        existingCategory.Name = req.Name;
        existingCategory.Description = req.Description;
        existingCategory.Status = req.Status;

        if (req.logoImage != null && req.logoImage.Length > 0)
        {
            var allowExtension = new[]
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };
            
            var extension = Path.GetExtension(req.logoImage.FileName).ToLowerInvariant();
            if (!allowExtension.Contains(extension))
            {
                throw new Exception("Invalid logo image extension ( only JPG, JPEG, or PNG)");
            }
            const long maxFileSize = 5 *  1024 * 1024;
            if (req.logoImage.Length > maxFileSize)
            {
                throw new Exception("Invalid logo image size");
            }
            
            var imageFolder = Path.Combine("uploads", "logeCategory");
            var uploadFolder = Path.Combine(
                Directory.GetCurrentDirectory(),"wwwroot",imageFolder
            );

            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }
            
            var fileName = $"{Guid.NewGuid()}{extension}";
            var neFilePath = Path.Combine(uploadFolder, fileName);
            await using (var stream = new FileStream(neFilePath, FileMode.Create))
            {
                await req.logoImage.CopyToAsync(stream);
            }

            if (!string.IsNullOrEmpty(oldLogoImage))
            {
                var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", oldLogoImage.Replace("/","\\"));
                if (File.Exists(oldFilePath))
                {
                    try
                    {
                        File.Delete(oldFilePath);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                        throw;
                    }
                }
            }
            
            existingCategory.LogoImage = Path.Combine(imageFolder, fileName).Replace("\\", "/");
            
        }
        else
        {
            existingCategory.LogoImage =  oldLogoImage;
        }
        
        var result = await _repository.UpdateCategoryAsync(existingCategory);
        return _mapper.Map<CategoryResDto>(result);
        


    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var entity = await _repository.GetCategoryByIdAsync(id);
        if (entity == null)
        {
            throw new Exception("Category not found");
        }

        if (!string.IsNullOrEmpty(entity.LogoImage))
        {
            var imageFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", entity.LogoImage.Replace("/", "\\"));
            if (File.Exists(imageFilePath))
            {
                try { File.Delete(imageFilePath); } catch { }
            }
        }

        await _repository.DeleteCategoryAsync(entity);
        return true;

    }
}