using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class ParentDto : EntityDto
    {
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string NationalId { get; set; }
        public bool IsActive { get; set; }
        public DateTime BirthDate { get; set; }
        public string ImagePath { get; set; }
        public ICollection<ParentPlayerDto> Players { get; set; }

    }
}
