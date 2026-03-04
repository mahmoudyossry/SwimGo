
using SwimGo.Core.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Application.Dto
{
    public class AreaDto : EntityDto
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public long StateId { get; set; }
        public string StateName { get; set; }
    }
}
