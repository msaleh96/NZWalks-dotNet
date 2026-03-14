using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        readonly IWalkRepositories walkRepositories;
        public WalksController(IWalkRepositories walkRepositories)
        {
            this.walkRepositories = walkRepositories;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? name, [FromQuery] SortOrder? sortBy, int page = 1, int pageSize = 10)
        {
            var walksDomain = await walkRepositories.GetAllAsync(name, sortBy, page, pageSize);

            var walkDto = new List<WalkDto>();

            foreach (var walkDomain in walksDomain)
            {
                walkDto.Add(new WalkDto
                {
                    Id = walkDomain.Id,
                    Name = walkDomain.Name,
                    Description = walkDomain.Description,
                    LengthInKm = walkDomain.LengthInKm,
                    WakeImageUrl = walkDomain.WakeImageUrl,
                    Difficulty = new DifficultyDto
                    {
                        Id = walkDomain.Difficulty.Id,
                        Name = walkDomain.Difficulty.Name
                    },
                    Region = new RegionDto
                    {
                        Id = walkDomain.Region.Id,
                        Name = walkDomain.Region.Name,
                        Code = walkDomain.Region.Code,
                        RegionImageUrl = walkDomain.Region.RegionImageUrl
                    }

                });
            }

            return Ok(walkDto);
        }

        [HttpPost]
        [ValidationModel]
        public async Task<IActionResult> CreateWalkAsync([FromBody]AddWalkDto addWalkDto)
        {

            var walkDomain = new Walk
            {
                Id = Guid.NewGuid(),
                Name = addWalkDto.Name,
                Description = addWalkDto.Description,
                LengthInKm = addWalkDto.LengthInKm,
                WakeImageUrl = addWalkDto.WakeImageUrl,
                DifficultyId = addWalkDto.DifficultyId,
                RegionId = addWalkDto.RegionId
            };

            walkDomain = await walkRepositories.CreateAsync(walkDomain);

            var walkDto = new WalkDto
            {
                Id = walkDomain.Id,
                Name = walkDomain.Name,
                Description = walkDomain.Description,
                LengthInKm = walkDomain.LengthInKm,
                WakeImageUrl = walkDomain.WakeImageUrl,
                Difficulty = new DifficultyDto
                {
                    Id = walkDomain.Difficulty.Id,
                    Name = walkDomain.Difficulty.Name
                },
                Region = new RegionDto
                {
                    Id = walkDomain.Region.Id,
                    Name = walkDomain.Region.Name,
                    Code = walkDomain.Region.Code,
                    RegionImageUrl = walkDomain.Region.RegionImageUrl
                }
            };
            return CreatedAtAction(nameof(GetById), new { id = walkDto.Id }, walkDto);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var walkDomain = await walkRepositories.GetByIdAsync(id);

            if (walkDomain == null)
            {
                return NotFound();
            }

            var walkDto = new WalkDto
            {
                Id = walkDomain.Id,
                Name = walkDomain.Name,
                Description = walkDomain.Description,
                LengthInKm = walkDomain.LengthInKm,
                WakeImageUrl = walkDomain.WakeImageUrl,
                Difficulty = new DifficultyDto
                {
                    Id = walkDomain.Difficulty.Id,
                    Name = walkDomain.Difficulty.Name
                },
                Region = new RegionDto
                {
                    Id = walkDomain.Region.Id,
                    Name = walkDomain.Region.Name,
                    Code = walkDomain.Region.Code,
                    RegionImageUrl = walkDomain.Region.RegionImageUrl
                }
            };
            return Ok(walkDto);
        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] AddWalkDto addWalkDto)
        {
            var walkDomain = new Walk
            {
                Name = addWalkDto.Name,
                Description = addWalkDto.Description,
                LengthInKm = addWalkDto.LengthInKm,
                WakeImageUrl = addWalkDto.WakeImageUrl,
                DifficultyId = addWalkDto.DifficultyId,
                RegionId = addWalkDto.RegionId
            };

            walkDomain = await walkRepositories.UpdateAsync(id, walkDomain);

            if (walkDomain == null)
            {
                return NotFound();
            }

            var walkDto = new Walk
            {
                Id = walkDomain.Id,
                Name = walkDomain.Name,
                Description = walkDomain.Description,
                LengthInKm = walkDomain.LengthInKm,
                WakeImageUrl = walkDomain.WakeImageUrl,
                DifficultyId = walkDomain.DifficultyId,
                RegionId = walkDomain.RegionId
            };

            return Ok(walkDto);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var walksDomain = await walkRepositories.DeleteAsync(id);

            if (walksDomain == null)
            {
                return NotFound();
            }

            var walkDto = new WalkDto
            {
                Id = walksDomain.Id,
                Name = walksDomain.Name,
                Description = walksDomain.Description,
                LengthInKm = walksDomain.LengthInKm,
                WakeImageUrl = walksDomain.WakeImageUrl,
                Difficulty = new DifficultyDto
                {
                    Id = walksDomain.Difficulty.Id,
                    Name = walksDomain.Difficulty.Name
                },
                Region = new RegionDto
                {
                    Id = walksDomain.Region.Id,
                    Name = walksDomain.Region.Name,
                    Code = walksDomain.Region.Code,
                    RegionImageUrl = walksDomain.Region.RegionImageUrl
                }

            };

            return Ok(walkDto);
        }

    }
}
