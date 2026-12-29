using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class RecommendationService : IRecommendationService
    {
        private readonly IRecommendationRepository _repository;
        private readonly IRecommendationImageRepository _imageRepository;
        private readonly IMapper _mapper;

        public RecommendationService(IRecommendationRepository repository,
                                     IRecommendationImageRepository imageRepository,
                                     IMapper mapper)

        {
            _repository = repository;
            _imageRepository = imageRepository;
            _mapper = mapper;
        }

        public async Task<RecommendationDto?> GetByIdAsync(int id)
        {
            var recommendation = await _repository.GetByIdAsync(id);
            return recommendation == null ? null : _mapper.Map<RecommendationDto>(recommendation);
        }

        public async Task<IEnumerable<RecommendationDto>> GetAllAsync()
        {
            var recommendations = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<RecommendationDto>>(recommendations);
        }

        public async Task<IEnumerable<RecommendationDto>> GetByBusinessIdAsync(int businessId)
        {
            var recommendations = await _repository.GetByBusinessIdAsync(businessId);
            return _mapper.Map<IEnumerable<RecommendationDto>>(recommendations);
        }

        public async Task<IEnumerable<RecommendationDto>> GetByRecommenderIdAsync(int recommenderId)
        {
            var recommendations = await _repository.GetByRecommenderIdAsync(recommenderId);
            return _mapper.Map<IEnumerable<RecommendationDto>>(recommendations);
        }

        public async Task<RecommendationDto> AddAsync(RecommendationPostDto dto)
        {
            var entity = _mapper.Map<Recommendation>(dto);
            entity.RecommendationDate = DateTime.UtcNow;

            var created = await _repository.AddAsync(entity);

            if (dto.ImagePaths.Count > 0)
            {
                foreach (var path in dto.ImagePaths)
                {
                    if (!string.IsNullOrWhiteSpace(path))
                    {
                        await _imageRepository.AddAsync(new RecommendationImage
                        {
                            RecommendationId = created.Id,
                            Path = path
                        });
                    }
                }
            }

            var full = await _repository.GetByIdAsync(created.Id);
            return _mapper.Map<RecommendationDto>(full ?? created);
        }

        public async Task UpdateAsync(RecommendationUpdateDto dto)
        {
            var existing = await _repository.GetByIdAsync(dto.Id);
            if (existing == null)
                throw new KeyNotFoundException($"Recommendation with id {dto.Id} was not found.");

            _mapper.Map(dto, existing);
            await _repository.UpdateAsync(existing);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
        public async Task<RecommendationDto?> AddImagesAsync(int recommendationId, IEnumerable<string> imagePaths)
        {
            var existing = await _repository.GetByIdAsync(recommendationId);
            if (existing == null)
                return null;

            foreach (var path in imagePaths)
            {
                if (!string.IsNullOrWhiteSpace(path))
                {
                    await _imageRepository.AddAsync(new RecommendationImage
                    {
                        RecommendationId = recommendationId,
                        Path = path
                    });
                }
            }

            return await GetByIdAsync(recommendationId);
        }


    }
}