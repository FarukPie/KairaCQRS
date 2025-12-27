using AutoMapper;
using KairaCQRS.DataAccess.Entities;
using KairaCQRS.Features.Mediator.Commands;
using KairaCQRS.Features.Mediator.Results;

namespace KairaCQRS.Mappings
{
    public class ProductMapping : Profile
    {
        public ProductMapping()
        {
            CreateMap<Product, GetProductsQueryResult>().ReverseMap();
            CreateMap<Product, CreateProductCommand>().ReverseMap();
            CreateMap<Product, GetProductByIdQueryResult>().ReverseMap();
            CreateMap<Product, UpdateProductCommand>().ReverseMap();
        }
    }
}
