using FlowerShop.Api.Data;
using FlowerShop.Api.DTOs.Flowers;
using FlowerShop.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace FlowerShop.Api.Controllers;

[ApiController]
[Route("api/flowers")]
public class FlowersController : ControllerBase
{
    private readonly FlowerShopDbContext _db;

    public FlowersController(FlowerShopDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<FlowerResponse>>> GetFlowers(
    [FromQuery] string? type,
    [FromQuery] decimal? minPrice,
    [FromQuery] decimal? maxPrice,
    CancellationToken cancellationToken)
    {
        if (minPrice is < 0)
        {
            ModelState.AddModelError(nameof(minPrice),
                "Minimum price must be zero or greater.");
        }

        if (maxPrice is < 0)
        {
            ModelState.AddModelError(nameof(maxPrice),
                "Maximum price must be zero or greater.");
        }

        if (minPrice is decimal min && maxPrice is decimal max && min > max)
        {
            ModelState.AddModelError(nameof(maxPrice),
                "Maximum price must be greater than or equal to minimum price.");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var query = _db.Flowers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(type))
        {
            var flowerType = type.Trim();
            query = query.Where(flower => flower.Type == flowerType);
        }

        if (minPrice is decimal lowerBound)
        {
            query = query.Where(flower => flower.Price >= lowerBound);
        }

        if (maxPrice is decimal upperBound)
        {
            query = query.Where(flower => flower.Price <= upperBound);
        }

        var flowers = await query
            .OrderBy(flower => flower.Id)
            .Select(flower => new FlowerResponse
            {
                Id = flower.Id,
                Name = flower.Name,
                Type = flower.Type,
                Price = flower.Price,
                Description = flower.Description
            })
            .ToListAsync(cancellationToken);

        return Ok(flowers);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FlowerResponse>> GetFlowerById(
    int id,
    CancellationToken cancellationToken)
    {
        var flower = await _db.Flowers
            .Where(flower => flower.Id == id)
            .Select(flower => new FlowerResponse
            {
                Id = flower.Id,
                Name = flower.Name,
                Type = flower.Type,
                Price = flower.Price,
                Description = flower.Description
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (flower is null)
        {
            return NotFound();
        }

        return Ok(flower);
    }

    [Authorize(Roles = OwnerAccountSeeder.RoleName)]
    [HttpPost]
    public async Task<ActionResult<FlowerResponse>> CreateFlower(
        [FromBody] CreateFlowerRequest request,
        CancellationToken cancellationToken)
    {
        var price = request.Price!.Value;

        if (decimal.Round(price, 2) != price)
        {
            ModelState.AddModelError(nameof(request.Price),
                "Price must have at most two decimal places.");
            return ValidationProblem(ModelState);
        }

        var flower = new Flower
        {
            Name = request.Name.Trim(),
            Type = request.Type.Trim(),
            Price = price,
            Description = request.Description?.Trim()
        };

        _db.Flowers.Add(flower);
        await _db.SaveChangesAsync(cancellationToken);

        var response = new FlowerResponse
        {
            Id = flower.Id,
            Name = flower.Name,
            Type = flower.Type,
            Price = flower.Price,
            Description = flower.Description
        };

        return CreatedAtAction(nameof(GetFlowerById), new { id = flower.Id }, response);
    }
}