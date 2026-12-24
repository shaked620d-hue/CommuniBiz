using AutoMapper;
using DAL.Models;
using DTO;

namespace BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Business
            CreateMap<Business, BusinessDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Name : string.Empty));

            CreateMap<BusinessPostDto, Business>();
            CreateMap<BusinessUpdateDto, Business>();

            // Category
            CreateMap<Category, CategoryDto>().ReverseMap();

            // Recommendation
            CreateMap<Recommendation, RecommendationDto>()
                .ForMember(dest => dest.BusinessName, opt => opt.MapFrom(src => src.Business != null ? src.Business.BusinessName : string.Empty))
                .ForMember(dest => dest.RecommenderName, opt => opt.MapFrom(src => src.Recommender != null ? src.Recommender.Name : string.Empty))
                .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => (int)src.Rating));

            CreateMap<RecommendationPostDto, Recommendation>()
                .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => (SatisfactionLevel)src.Rating))
                .ForMember(dest => dest.Images, opt => opt.Ignore()); // התמונות מטופלות בנפרד ב-Service

            CreateMap<RecommendationUpdateDto, Recommendation>()
                .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => (SatisfactionLevel)src.Rating));

            // RecommendationImage
            CreateMap<RecommendationImage, RecommendationImageDto>().ReverseMap();

            // User
            CreateMap<User, UserDto>();
            CreateMap<UserRegisterDto, User>();
            CreateMap<UserUpdateDto, User>();
        }
    }
}
