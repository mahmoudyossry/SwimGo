using SwimGo.Core.Global.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.IDto
{
    public interface IPagingInputDto
    {
        int PageNumber { get; set; }
        int PageSize { get; set; }
        string OrderByField { get; set; }
        string OrderType { get; set; }
        string SearchTerm { get; set; }
        string HiddenFilter { get; set; }
        long? ClubId { get; set; }
        bool? IsActive { get; set; }
    }
}
