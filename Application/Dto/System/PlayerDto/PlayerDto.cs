using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class PlayerDto : EntityDto
    {
        public long ClubId { get; set; }
        public string ClubName { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string EmergencyContact { get; set; }
        public string Email { get; set; }
        public string NationalId { get; set; }
        public string MedicalNotes { get; set; }
        public int SkillLevel { get; set; }
        public int Floating { get; set; }
        public int Breathing { get; set; }
        public int Freestyle { get; set; }
        public int Backstroke { get; set; }
        public int Butterfly { get; set; }
        public int Starts { get; set; }
        public string LevelNote { get; set; }
        public int Gender { get; set; }
        public bool IsActive { get; set; }
        public DateTime BirthDate { get; set; }
        public string ImagePath { get; set; }
        public long? ParentId { get; set; }
        public ParentDto? Parent { get; set; }
        public ICollection<SubscriptionDto> Subscriptions { get; set; }
        public ICollection<PlayerClubDto> PlayerClubs { get; set; }
    }
    public class ChangeSkillLevelDto 
    {
        public long PlayerId { get; set; }
        public int SkillLevel { get; set; }
        public int Floating { get; set; }
        public int Breathing { get; set; }
        public int Freestyle { get; set; }
        public int Backstroke { get; set; }
        public int Butterfly { get; set; }
        public int Starts { get; set; }
        public string LevelNote { get; set; }

    }
}
