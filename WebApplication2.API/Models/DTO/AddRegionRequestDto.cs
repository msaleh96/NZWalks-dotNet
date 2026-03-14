using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTO
{
    public class AddRegionRequestDto
    {
        [Required]
        [MinLength(3, ErrorMessage = "Code has to be min 3 carc.")]
        [MaxLength(3, ErrorMessage = "Code has to be max 10 carc.")]
        public string Code { get; set; }

        [Required]
        [MinLength(3, ErrorMessage = "Name has to be min 3 carc.")]
        [MaxLength(3, ErrorMessage = "Name has to be max 10 carc.")]
        public string Name { get; set; }

        public string RegionImageUrl { get; set; }
    }
}
