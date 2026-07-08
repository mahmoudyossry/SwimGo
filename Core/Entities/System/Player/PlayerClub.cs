using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Entities
{
    public class PlayerClub:Entity
    {
        public long PlayerId { get; set; }
        [ForeignKey("PlayerId")]
        public Player Player { get; set; }
        public long ClubId { get; set; }
        [ForeignKey("ClubId")]
        public Club Club { get; set; }
    }
}
