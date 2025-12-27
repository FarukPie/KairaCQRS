using AutoMapper;
using KairaCQRS.DataAccess.Entities;
using KairaCQRS.Features.CQRS.Results.CategoryResults;

namespace KairaCQRS.Mappings
{
    public class CategoryMapping : Profile
    {
        public CategoryMapping()
        {
            CreateMap<Category, GetCategoryQueryResult>().ReverseMap();
        }
    }
}
