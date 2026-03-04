
using SwimGo.Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace SwimGo.Application.Dto
{
    public class CourtTypeDto : EntityDto
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
    }
}
