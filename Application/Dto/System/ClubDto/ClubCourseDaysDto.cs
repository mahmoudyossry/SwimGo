

namespace SwimGo.Application.Dto
{
    public class ClubCourseDaysDto : EntityDto
    {
        public string Name { get; set; }
        public List<DayOfWeek> Days { get; set; }
        public long ClubId { get; set; }
    }
}
