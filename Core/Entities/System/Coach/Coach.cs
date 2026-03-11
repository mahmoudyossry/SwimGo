using SwimGo.Core.Entities.Base;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Entities
{
    public class Coach : FullAuditEntity
    {
        public long ClubId { get; set; }
        [ForeignKey("ClubId")]
        public Club Club { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string NationalId { get; set; }
        public string Notes { get; set; }
        public int Level { get; set; }
        public bool IsActive { get; set; }
        public DateTime BirthDate { get; set; }
        public string Specialization { get; set; }
        public int ExperienceYears { get; set; }
        public string ImagePath { get; set; }
        public ICollection<Course> Courses { get; set; }
    }
}
