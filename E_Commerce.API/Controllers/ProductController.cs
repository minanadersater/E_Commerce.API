using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTO.Products;
using E_Commerce.Application.DTO_s.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace E_Commerce.API.Controllers
{
  
    public class ProductController (IProductServices productServices): ApiBaseController
    {
        
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAllProducts(int? brandId, int? typeId, CancellationToken ct)
         {
            var Products = await productServices.GetAllProductsAsync(brandId, typeId, ct);
            var Result = ToActionResult(Products);

            return Result;
        }
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands(CancellationToken ct)
        {
            var Brands = await productServices.GetAllProductBransAsync();
            var Result = ToActionResult(Brands);

            return Result;
        }
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAlltypes(CancellationToken ct)
        {
            var types = await productServices.GetAllProductTypesAsync(ct);
            return ToActionResult<IReadOnlyList<TypeDto>>(types)    ;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProductByID(int id ,CancellationToken ct)
        {
            var Product = await productServices.GetByIdAsync(id);
            var Result = ToActionResult(Product);

            return Result ;
        }
    }
}
