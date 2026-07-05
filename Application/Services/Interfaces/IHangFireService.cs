using SwimGo.Application.Dto;
using SwimGo.Core.Entities;
using SwimGo.Core.IDto;

namespace SwimGo.Application.Services.Interfaces
{
    public interface IHangFireService
    {
        Task UpdateSessionsAttendance();
        Task UpdateCoursesEndDate();
    }
}
