 
using Microsoft.AspNetCore.Mvc;
 
using Microsoft.EntityFrameworkCore;
using usermanager.Data;
using usermanager.Models;
using usermanager.Services;

namespace usermanager.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CollegeController : ControllerBase
    {
        private readonly UniversityApiService _apiService;
        private readonly IConfiguration _configuration;
        private readonly UserManagerDbContext _dbContext;

        public CollegeController(UniversityApiService apiService, IConfiguration configuration, UserManagerDbContext dbContext)
        {
            _apiService = apiService;
            _configuration = configuration;
            _dbContext = dbContext;
        }

       
        [HttpGet("seed/{country}")]
        public async Task<IActionResult> SeedColleges(string country)
        {
            
            var externalColleges = await _apiService.GetUniversitiesByCountryAsync(country);

            if (!externalColleges.Any())
            {
                return BadRequest("No university data found or API is down.");
            }

            int addedCount = 0;
            int skippedCount = 0;

            try
            {
                // 2. Filter duplicates and save directly to SQL Server database via EF Core
                foreach (var college in externalColleges)
                {
                    // Check if the college name already exists in the database
                    bool exists = await _dbContext.Universities.AnyAsync(u => u.Name == college.Name);
                    if (!exists)
                    {
                        await _dbContext.Universities.AddAsync(new CollegeEntity
                        {
                            Name = college.Name,
                            Country = college.Country,
                            WebsiteUrl = college.WebPages.FirstOrDefault() ?? "",
                            CreatedAt = DateTime.UtcNow
                        });
                        addedCount++;
                    }
                    else
                    {
                        skippedCount++;
                    }
                }

                // 3. Save changes in a single transaction
                if (addedCount > 0)
                {
                    await _dbContext.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while seeding to the database: {ex.Message}");
            }

            return Ok(new
            {
                Message = $"Successfully seeded colleges from the API directly to the database.",
                FetchedCount = externalColleges.Count,
                InsertedCount = addedCount,
                SkippedCount = skippedCount
            });
        }

       
        [HttpGet]
        public async Task<IActionResult> GetColleges()
        {
            var colleges = await _dbContext.Universities.OrderBy(c => c.Name).ToListAsync();
            
            return Ok(colleges);
        }

     
    }
}
