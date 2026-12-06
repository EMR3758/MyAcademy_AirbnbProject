using MyAcademy_AirbnbProject.Dtos.HouseDtos;

namespace MyAcademy_AirbnbProject.Services.Abstract
{
    public interface IHouseService
    {
        Task<List<ResultByIdDto>> GetAllHousesAsync();
        Task<GetByIdHouseDto> GetHouseByIdAsync(string id);
        Task CreateHouseAsync(CreateHouseDto houseDto);
        Task UpdateHouseAsync(UpdateHouseDto houseDto); 
        Task DeleteHouseAsync(string id);
    }
}
