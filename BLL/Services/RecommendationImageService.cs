using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class RecommendationImageService : IRecommendationImageService
    {
        private readonly IRecommendationImageRepository _repository;
        private readonly IMapper _mapper;


        public RecommendationImageService(IRecommendationImageRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<RecommendationImageDto?> GetByIdAsync(int id)
        {
            var image = await _repository.GetByIdAsync(id);
            return image == null ? null : _mapper.Map<RecommendationImageDto>(image);
        }

        public async Task<IEnumerable<RecommendationImageDto>> GetAllAsync()
        {
            var images = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<RecommendationImageDto>>(images);
        }

        public async Task<IEnumerable<RecommendationImageDto>> GetByRecommendationIdAsync(int recommendationId)
        {
            var images = await _repository.GetByRecommendationIdAsync(recommendationId);
            return _mapper.Map<IEnumerable<RecommendationImageDto>>(images);
        }

        public async Task<RecommendationImageDto> AddAsync(RecommendationImageDto dto)
        {
            var entity = _mapper.Map<RecommendationImage>(dto);
            var created = await _repository.AddAsync(entity);
            return _mapper.Map<RecommendationImageDto>(created);
        }

        public async Task UpdateAsync(RecommendationImageDto dto)
        {
            var entity = _mapper.Map<RecommendationImage>(dto);
            await _repository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

    }

}