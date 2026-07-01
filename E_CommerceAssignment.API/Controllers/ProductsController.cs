using E_CommerceAssignment.Application.Common;
using E_CommerceAssignment.Application.Contracts;
using E_CommerceAssignment.Application.Dtos.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceAssignment.API.Controllers
{
    public class ProductsController : BaseAPIController
    {
        private readonly IProductSevice productSevice;

        public ProductsController(IProductSevice productSevice)
        {
            this.productSevice = productSevice;
        }
        #region GetAllProduct
        [HttpGet]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProducts([FromQuery] ProductQueryParams queryParams, CancellationToken ct)
        {
            var result = await productSevice.GetAllProductAsync(queryParams, ct);
            return ToActionResult(result);

        }
        #endregion

        #region Get Product by Id
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductDto>> GetProductById(int id, CancellationToken ct)
        {
            var product = await productSevice.GetProductByIdAsync(id, ct);
            return ToActionResult(product);
        }
        #endregion
        #region Get All Brands
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands(CancellationToken ct)
        {
            var brands = await productSevice.GetAllBrandsAsync(ct);
            return ToActionResult(brands);
        }
        #endregion
        #region Get All Types
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes(CancellationToken ct)
        {
            var result = await productSevice.GetAllTypesAsync(ct);
            return ToActionResult(result);
        }
        #endregion


    }
}
