using SwimGo.Core.Entities.Base;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Entities
{
    public class Parent : FullAuditEntity
    {
        public string UserId { get; set; }
        public IApplicationUser User { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string NationalId { get; set; }
        public bool IsActive { get; set; }
        public DateTime BirthDate { get; set; }
        public string ImagePath { get; set; }
        public ICollection<Player> Players { get; set; }
    }
}
