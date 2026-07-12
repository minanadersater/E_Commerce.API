using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTO.Products;
using E_Commerce.Application.DTO_s.Products;
using E_Commerce.Application.Params;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
{
    public class ProductServices : IProductServices
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public ProductServices(IUnitOfWork unitOfWork,IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        

        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllProductBransAsync(CancellationToken ct = default)
        {
            var Brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);
            var mappedBrands = mapper.Map<IReadOnlyList<ProductBrand>, IReadOnlyList<BrandDto>>(Brands);
            return Result<IReadOnlyList<BrandDto>>.ok(mappedBrands);
        }

        public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams, CancellationToken ct = default)
        {
            var spec =new ProductSpecifications(queryParams);
            var Products = await unitOfWork.GetRepository<Product, int>().GetAllwithSpecificationsAsync(spec, ct);
            var mappedProducts = mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductDto>>(Products);
            var coutSpec = new ProductSpecifications(queryParams);
            var totalCount = await unitOfWork.GetRepository<Product, int>().GetProductCountSpecificationsAsync(coutSpec, ct);
            return Result<PaginatedResult<ProductDto>>.ok(new PaginatedResult<ProductDto>(mappedProducts,queryParams.PageIndex , Products.Count, totalCount));
        }
       

        

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllProductTypesAsync(CancellationToken ct = default)
        {
            var Types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync(ct);
            var mappedBrands = mapper.Map<IReadOnlyList<ProductType>, IReadOnlyList<TypeDto>>(Types);
            return Result<IReadOnlyList<TypeDto>>.ok(mappedBrands);
        }

        public async Task<Result<ProductDto>> GetByIdAsync(int id, CancellationToken ct = default)
         {
            var product = await unitOfWork.GetRepository<Product, int>().GetByIdwithSpecificationsAsync(new ProductSpecifications(id), ct);
            if (product is null)
                return Result<ProductDto>.Fail(Error.NotFound("Product.NotFound", $"Product With id :{id}is not found"));
            var mappedProduct =mapper.Map<Product,ProductDto>(product); 
            // return Result<ProductDto>.ok(mappedProduct); 
            return mappedProduct;
        }

       
    }
}
