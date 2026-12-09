using KASHOP.BLL.common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL
{
     public interface ICategoryService
    {
        Task<Result<List<CategoryResponse>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<CategoryResponse?>> GetByIdAsync(int id, CancellationToken cancellationToken = default );
        Task<Result<bool>> CreateAsync(CategoryRequest category, CancellationToken cancellationToken = default);
        Task<Result<bool>> UpdateAsync(int id, CategoryRequest category, CancellationToken cancellationToken = default);
        Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);



    }
}
