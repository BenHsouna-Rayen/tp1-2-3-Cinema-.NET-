using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace TP2.Models;
public class ReviewService
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewService(IOptions<MongoDbSettings> options)
    {
        var client = new MongoClient(options.Value.ConnectionString);
        _reviews = client.GetDatabase(options.Value.DatabaseName)
            .GetCollection<Review>("reviews");
    }

    public Task<List<Review>> GetByMovieAsync(int movieId) =>
        _reviews.Find(r => r.MovieId == movieId).ToListAsync();

    public Task AddAsync(Review review) => _reviews.InsertOneAsync(review);
}