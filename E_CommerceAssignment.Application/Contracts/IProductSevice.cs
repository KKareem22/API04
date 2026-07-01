using E_CommerceAssignment.Application.Common;
using E_CommerceAssignment.Application.Dtos.Products;

namespace E_CommerceAssignment.Application.Contracts
{
    public interface IProductSevice
    {
        Task<Result<PaginatedResult<ProductDto>>> GetAllProductAsync(ProductQueryParams queryParams, CancellationToken ct = default);
        Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default);
        Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default);
        Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default);
    }
}
