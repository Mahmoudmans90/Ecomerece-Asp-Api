using Ecomerece.Api.Attributes;
using Ecomerece.Application.Common;
using Ecomerece.Application.Contructs;
using Ecomerece.Application.Dto_s.Product;
using Ecomerece.Application.Params;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecomerece.Api.Controllers
{
   
    public class ProductController(IProductService productService) : BaseApiController 
    {
        [Authorize]
        [HttpGet]
        [RedisCash(5000)]
        public async Task<ActionResult<PagonatedResult<ProductDto>>> GetALlProducts([FromQuery] ProductQueryParams queryParams ,CancellationToken ct)
        {
            var products = await productService.GetAllProductAsync(queryParams, ct);
            return ToActionResult<PagonatedResult<ProductDto>>(products);
        }
        [HttpGet("Brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetALlBrands(CancellationToken ct)
        {
            var Brands = await productService.GetAllBrandsAsync(ct);
            return ToActionResult(Brands);
        }
        [HttpGet("Types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetALllTypes(CancellationToken ct)
        {
            var Types = await productService.GetAllTypeAsync(ct);
            return ToActionResult(Types);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProductById( int id,CancellationToken ct)
        {
            var product = await productService.GetProductByIdAsync(  id ,ct);
            return ToActionResult(product);
        }
    }
}
