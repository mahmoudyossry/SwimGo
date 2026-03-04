using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class PlayerSignUpDto 
    {
        public string Id { get; set; }
        public string ExternalUserId { get; set; }
        [Required(ErrorMessage = "Name required")]
        public string? FullName { get; set; }
        public string? FaceBookLink { get; set; }
        public string? ImgProfilePath { get; set; }
        [Required(ErrorMessage = "Phone required")]
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        [Required(ErrorMessage = "Password required")]
        public string Password { get; set; }
        public long? StateId { get; set; }
        public long? AreaId { get; set; }
        public decimal? Longitude { get; set; }
        public decimal? Latitude { get; set; }
    }
}
