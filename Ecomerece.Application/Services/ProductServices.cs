using AutoMapper;
using Ecomerece.Application.Common;
using Ecomerece.Application.Contructs;
using Ecomerece.Application.Dto_s.Product;
using Ecomerece.Application.Params;
using Ecomerece.Application.Spacifications;
using Ecomerece.Domain.Contracts;
using Ecomerece.Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Services
{
    
    public class ProductServices : IProductService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mepper;

        public ProductServices(IUnitOfWork unitOfWork , IMapper mepper  )
        {
            this.unitOfWork = unitOfWork;
            this.mepper = mepper;
        }
        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await unitOfWork.GetRepository<ProductsBrand, int>().GetAllAsync(ct);
            var mappedPrands = mepper.Map<IReadOnlyList<ProductsBrand>, IReadOnlyList<BrandDto>>(brands);
            return Result<IReadOnlyList<BrandDto>>.Ok(mappedPrands);
        }

        public async Task<Result<PagonatedResult<ProductDto>>> GetAllProductAsync(ProductQueryParams queryParams, CancellationToken ct = default)
        {
            var spacifications = new ProductSpacification( queryParams);
            var Countspacifications = new ProductCountSpacification(queryParams);

            var products = await unitOfWork.GetRepository<Product, int>().GetAllWithSpecificationsAsync(spacifications ,ct);
            var productsCount = await unitOfWork.GetRepository<Product, int>().GetCountWithSpecificationsAsync(Countspacifications, ct);
            var mappedProducts= mepper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductDto>>(products);
            return Result<PagonatedResult<ProductDto>>.Ok(new PagonatedResult<ProductDto>(mappedProducts , queryParams.PageIndex , mappedProducts.Count , productsCount));
        }

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypeAsync(CancellationToken ct = default)
        {
            var types = await unitOfWork.GetRepository<ProductsType, int>().GetAllAsync(ct);
            var mappedTypes= mepper.Map<IReadOnlyList<ProductsType>, IReadOnlyList<TypeDto>>(types);
            return Result<IReadOnlyList<TypeDto>>.Ok(mappedTypes);
        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            var spacifications = new ProductSpacification(id);

            var product = await unitOfWork.GetRepository<Product, int>().GetByIdWithSpacificationAsync(spacifications, ct);
            if (product is null)
            {
                return Result<ProductDto>.Fail(Error.NotFound("Product.NotFound", $"No Product found with id {id}"));
            }
            var mappedProduct = mepper.Map<Product, ProductDto>(product);
            return Result< ProductDto>.Ok(mappedProduct);
        }
    }
}
