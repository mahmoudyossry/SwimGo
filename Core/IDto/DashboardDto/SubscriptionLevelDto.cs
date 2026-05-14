using SwimGo.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SwimGo.Core.IDto
{
    public class SubscriptionLevelDto
    {
        public long LevelId { get; set; }

        public string LevelName { get; set; } = string.Empty;

        public int SubscriptionsCount { get; set; }
    }
}
