using Microsoft.AspNetCore.Identity;
using SwimGo.Application.Dto;
using SwimGo.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SwimGo.Core.IDto;

namespace SwimGo.Application.Services.Interfaces
{
    public interface IDashboardService 
    {
        Task<List<SubscriptionMonthCountDto>> GetLast3MonthsCount(long clubId);
        Task<List<SubscriptionLevelDto>> GetGroupedByLevel(DashboardInputDto inputDto);
        Task<AttendanceRateDto> GetAttendanceRate(DashboardInputDto inputDto);
        Task<List<TopCoachRevenueDto>> GetTopRevenueCoaches(DashboardInputDto inputDto);
        Task<RevenueSummaryDto> GetRevenueBlocks(DashboardInputDto inputDto);
    }
}
