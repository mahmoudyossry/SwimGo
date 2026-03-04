using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Core.Entities
{
    public class Club : FullAuditEntity
    {
        public string ClubName { get; set; }
        [MaxLength(260)]
        public string? ClubDes { get; set; }
        public string? ClubContact { get; set; }
        public string? ClubImg { get; set; }
        public string? ClubAddress { get; set; }
        public string? RefundPolicy { get; set; }
        public long StateId { get; set; }
        [ForeignKey("StateId")]
        public State State { get; set; }
        public long AreaId { get; set; }
        [ForeignKey("AreaId")]
        public Area Area { get; set; }
        [Column(TypeName = "decimal(12,9)")]
        public decimal Longitude { get; set; }
        [Column(TypeName = "decimal(12,9)")]
        public decimal Latitude { get; set; }
        public bool IsActive { get; set; }
        public bool IsAppDisplay { get; set; }
        public int MinHourPrice { get; set; }
        public int MaxHourPrice { get; set; }
        public DateTime WorkingFrom { get; set; }
        public DateTime WorkingTo { get; set; }
        public float Rate { get; set; }
        public ICollection<ClubImg> Images { get; set; }
        public ICollection<UserClub> UserClubs { get; set; }
    }
}
