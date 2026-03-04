using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SwimGo.Core.IDto
{
    public interface ICourtPagingInputDto:IPagingInputDto
    {
        public long AreaId { get; set; }
        public long CourtTypeId { get; set; }
        public int? PriceFrom { get; set; }
        public int? PriceTo{ get; set; }
        public decimal? Longitude { get; set; }
        public decimal? Latitude { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? Time { get; set; }
    }
}
