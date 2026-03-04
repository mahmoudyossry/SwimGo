using SwimGo.Core.Entities.Base;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Entities
{
    public class State :Entity
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public ICollection<Area> Areas { get; set; }

    }
}
