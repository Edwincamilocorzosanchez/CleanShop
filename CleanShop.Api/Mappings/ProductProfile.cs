using System;
using AutoMapper;
using CleanShop.Api.DTOs;
using CleanShop.Domain.Entities;
using CleanShop.Domain.ValueObjects;

namespace CleanShop.Application.Mappings;

public sealed class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.Sku, m => m.MapFrom(s => s.Sku.Value));

        CreateMap<CreateProductRequest, Product>()
            .ConstructUsing(src => new Product(
                src.Name,
                Sku.Create(src.Sku),
                src.Price,
                src.Stock
            ));


        CreateMap<UpdateProductRequest, Product>()
            .ConstructUsing(src => new Product(
                src.Name,
                Sku.Create(src.Sku),
                src.Price,
                src.Stock
            ));
    }
}
