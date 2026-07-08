using SwimGo.Core.Entities.Base;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Entities
{
    public class Player : FullAuditEntity
    {
        public string UserId { get; set; }
        public IApplicationUser User { get; set; }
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
        [ForeignKey("ParentId")]
        public Parent Parent { get; set; }
        public ICollection<Subscription> Subscriptions { get; set; }
        public ICollection<PlayerClub> PlayerClubs { get; set; }
    }
}
