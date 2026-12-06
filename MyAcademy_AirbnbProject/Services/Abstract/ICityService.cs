using MyAcademy_AirbnbProject.Dtos.CityDtos;

namespace MyAcademy_AirbnbProject.Services.Abstract
{
    public interface ICityService
    {
        Task<List<ResultCityDto>> GetAllCitiesAsync();
        Task CreateCityAsync(CreateCityDto createCityDto);
        Task UpdateCityAsync(UpdateCityDto updateCityDto);
        Task DeleteCityAsync(string id);
        Task<GetByIdCityDto> GetByIdCityAsync(string id);
    }
}
