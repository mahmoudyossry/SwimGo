using SwimGo.Core.Entities.Base;
using SwimGo.Core.Global.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Entities
{
    public class CourseType : Entity
    {
        public long? ClubId { get; set; }
        [ForeignKey("ClubId")]
        public Club Club { get; set; }
        public string Name { get; set; }
        public string WhatsappMessage { get; set; }
    }
}
