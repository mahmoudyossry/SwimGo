using SwimGo.Application.Dto;
using SwimGo.Core.IDto;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SwimGo.Application.Dto
{
    public class ClubNearbyInputDto 
    {
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        public long CourtTypeId { get; set; }
        public DateTime Date { get; set; }
    }
}
