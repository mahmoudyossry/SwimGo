using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class ClubAllDto : EntityDto
    {
        public string ManangerId { get; set; }
        public string ManangerName { get; set; }

        [MaxLength(60)]
        public string ClubName { get; set; }
        [MaxLength(260)]
        public string? ClubDes { get; set; }
        public string? ClubContact { get; set; }
        public string? ClubImg { get; set; }
        public string? ClubAddress { get; set; }
        public long StateId { get; set; }
        public long AreaId { get; set; }
        public decimal Longitude { get; set; }
        public decimal Latitude { get; set; }
        public bool IsActive { get; set; }
        public float Rate { get; set; }
        public int MinHourPrice { get; set; }
        public int MaxHourPrice { get; set; }
        public bool IsFavourite { get; set; }
    }
}
