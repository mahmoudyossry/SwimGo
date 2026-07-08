using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class PlayerCreateDto : EntityDto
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
        public int Gender { get; set; }
        public bool IsActive { get; set; }
        public DateTime BirthDate { get; set; }
        public string ImagePath { get; set; }
        public long? ParentId { get; set; }
        public SubscriptionDto NewSubscription { get; set; }
        public ParentDto NewParent { get; set; }
    }
}
