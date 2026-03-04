
using SwimGo.Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace SwimGo.Application.Dto
{
    public class StateDto : EntityDto
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public ICollection<AreaDto> Areas { get; set; }
    }
}
