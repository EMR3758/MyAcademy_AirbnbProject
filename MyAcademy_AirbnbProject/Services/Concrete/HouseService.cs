using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MyAcademy_AirbnbProject.Dtos.HouseDtos;
using MyAcademy_AirbnbProject.Entities;
using MyAcademy_AirbnbProject.Services.Abstract;
using MyAcademy_AirbnbProject.Settings;

namespace MyAcademy_AirbnbProject.Services.Concrete
{
    public class HouseService : IHouseService
    {
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMapper _mapper;

        public HouseService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var database = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _houseCollection = database.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);            _mapper = mapper;
        }

        public async Task CreateHouseAsync(CreateHouseDto houseDto)
        {
            var values = _mapper.Map<House>(houseDto);
            await _houseCollection.InsertOneAsync(values);

        }

        public async Task DeleteHouseAsync(string id)
        {
            await _houseCollection.DeleteOneAsync(x => x.HouseId == id);
        }

        public async Task<List<ResultByIdDto>> GetAllHousesAsync()
        {
            var values = await _houseCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultByIdDto>>(values);
        }

        public async Task<GetByIdHouseDto> GetHouseByIdAsync(string id)
        {
            var value = await _houseCollection.Find(x => x.HouseId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdHouseDto>(value);
        }

        public Task UpdateHouseAsync(UpdateHouseDto houseDto)
        {
            throw new NotImplementedException();
        }
    }
}
