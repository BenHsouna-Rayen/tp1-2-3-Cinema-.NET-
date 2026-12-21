using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TP2.Models;

namespace TP2.Services;

public record RentalResult(bool Success, string? Error = null);

public class RentalService
{
    private readonly ApplicationDbContext _catalog;
    private readonly RentalDbContext _rental;

    public RentalService(ApplicationDbContext catalog, RentalDbContext rental)
    {
        _catalog = catalog;
        _rental = rental;
    }

    public async Task<List<Customer>> GetCustomersAsync()
    {
        return await _rental.Customers.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<RentalResult> RentAsync(int movieId, int customerId)
    {
        var movie = await _catalog.Movies.FindAsync(movieId);
        if (movie is null)
            return new RentalResult(false, "Film introuvable.");

        if (!movie.IsAvailable)
            return new RentalResult(false, "Ce film n'est pas disponible.");

        var customerExists = await _rental.Customers.AnyAsync(c => c.Id == customerId);
        if (!customerExists)
            return new RentalResult(false, "Client introuvable.");

        // Step 1: rental database
        var rental = new Rental
        {
            MovieId = movieId,
            CustomerId = customerId,
            RentedAt = DateTime.UtcNow
        };
        _rental.Rentals.Add(rental);
        await _rental.SaveChangesAsync();

        // Step 2: catalogue database
        try
        {
            movie.IsAvailable = false;
            await _catalog.SaveChangesAsync();
        }
        catch (Exception)
        {
            // Compensation: undo step 1
            _rental.Rentals.Remove(rental);
            await _rental.SaveChangesAsync();
            return new RentalResult(false,
                "Erreur lors de la mise à jour du catalogue. La location a été annulée.");
        }

        return new RentalResult(true);
    }
}