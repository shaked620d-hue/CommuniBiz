using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class BusinessService : IBusinessService
    {
        private readonly IBusinessRepository _businessRepository;
        private readonly IMapper _mapper;


        public BusinessService(IBusinessRepository businessRepository, IMapper mapper)
        {
            _businessRepository = businessRepository;
            _mapper = mapper;
        }

        public async Task<BusinessDto?> GetByIdAsync(int id)
        {
            var business = await _businessRepository.GetByIdAsync(id);
            return business == null ? null : _mapper.Map<BusinessDto>(business);
        }

        public async Task<IEnumerable<BusinessDto>> GetAllAsync()
        {
            var business = await _businessRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<BusinessDto>>(business);
        }

        public async Task<BusinessDto> AddAsync(BusinessPostDto businessPostDto)
        {
            var business = _mapper.Map<Business>(businessPostDto);
            var createdBusiness = await _businessRepository.AddAsync(business);
            return _mapper.Map<BusinessDto>(createdBusiness);
        }

        public async Task<bool> UpdateAsync(BusinessUpdateDto businessUpdateDto)
        {
            var existing = await _businessRepository.GetByIdAsync(businessUpdateDto.Id);
            if (existing == null) return false;

            _mapper.Map(businessUpdateDto, existing);
            await _businessRepository.UpdateAsync(existing);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _businessRepository.GetByIdAsync(id);
            if (existing == null) return false;

            await _businessRepository.DeleteAsync(id);
            return true;
        }

        public async Task<IEnumerable<BusinessDto>> GetByCategoryIdAsync(int categoryId)
        {
            var businesses = await _businessRepository.GetByCategoryIdAsync(categoryId);
            return _mapper.Map<IEnumerable<BusinessDto>>(businesses);
        }

        public async Task<IEnumerable<BusinessDto>> GetByUserIdAsync(int userId)
        {
            var businesses = await _businessRepository.GetByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<BusinessDto>>(businesses);
        }

        public async Task<IEnumerable<BusinessDto>> SearchByNameAsync(string name)
        {
            var businesses = await _businessRepository.SearchByNameAsync(name);
            return _mapper.Map<IEnumerable<BusinessDto>>(businesses);
        }
    }
}
