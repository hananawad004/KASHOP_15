using KASHOP.BLL.common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL
{
    public interface IProductService
    {
        Task<Result<List<ProductResponse>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<ProductResponse?>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Result<bool>> CreateAsync(ProductRequest product, CancellationToken cancellationToken = default);
        Task<Result<bool>> UpdateAsync(int id, ProductRequest product, CancellationToken cancellationToken = default);
        Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
