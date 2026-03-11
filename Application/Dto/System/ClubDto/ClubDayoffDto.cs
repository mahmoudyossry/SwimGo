

namespace SwimGo.Application.Dto
{
    public class ClubDayoffDto : EntityDto
    {
        public bool IsWeekly { get; set; }
        public DayOfWeek? DayOfWeek { get; set; }
        public DateTime? Date { get; set; }
        public string Reason { get; set; }
        public long ClubId { get; set; }
    }
}
