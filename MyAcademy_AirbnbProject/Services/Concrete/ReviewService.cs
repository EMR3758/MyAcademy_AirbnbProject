using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MyAcademy_AirbnbProject.Dtos.ReviewDtos;
using MyAcademy_AirbnbProject.Entities;
using MyAcademy_AirbnbProject.Services.Abstract;
using MyAcademy_AirbnbProject.Settings;

namespace MyAcademy_AirbnbProject.Services.Concrete
{
    public class ReviewService : IReviewService
    {
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMapper _mapper;

        public ReviewService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            _mapper = mapper;
            var client = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var database = client.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _reviewCollection = database.GetCollection<Review>("Reviews");
            
        }

        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var value = _mapper.Map<Review>(createReviewDto);
            await _reviewCollection.InsertOneAsync(value);
        }

        public async Task DeleteReviewAsync(string id)
        {
            await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        }

        public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var reviews = await _reviewCollection.Find(x => true).ToListAsync();
            return reviews.Select(_mapper.Map<ResultReviewDto>).ToList();
        }

        public async Task<double> GetAverageRatingAsync()
        {
            var values = await _reviewCollection.Find(x => x.IsActive == true && x.Status == "Onaylandı").ToListAsync();
            return Math.Round(values.Average(x => x.Rating), 1);
        }

        public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
        {
            var review = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReviewDto>(review);
        }

        public async Task<long> GetLast30DaysReviewCountAsync()
        {
            var last30Days = DateTime.Now.AddDays(-30);
            return await _reviewCollection.CountDocumentsAsync(x=>x.CreatedDate >= last30Days);

        }

        public async Task<long> GetPublishedReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => x.IsActive==true && x.Status=="Onaylandı");
        }

        public async Task<long> GetTotalReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => true);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var value = _mapper.Map<Review>(updateReviewDto);
            await _reviewCollection.FindOneAndReplaceAsync(x => x.ReviewId == updateReviewDto.ReviewId, value);
        }
        
    }
}
