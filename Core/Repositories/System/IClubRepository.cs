using SwimGo.Core.Entities;

using SwimGo.Core.IDto;
using SwimGo.Core.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.Repositories
{
    public interface IClubRepository : IRepository<Club>
    {
        Task<Club> GetWithChildren(long id);
        Task<Club> GetWithChildrenforPlayer(long id, long type);
        Task<Tuple<ICollection<Club>, int>> PlayerSearch(ICourtPagingInputDto courtPagingInputDto);
        Task<Tuple<ICollection<Club>, int>> GetAllFavouriteAsync(ICourtPagingInputDto courtPagingInputDto);
        Task<List<Club>> GetBookingTableForNearbyClub(double longitude, double latitude, DateTime date, long type = 1);
        Task<bool> AddToFavourite(long id);
        Task<bool> RemoveFavourite(long id);
        Task<bool> IsFavourite(long id);
        Task<List<long>> GetAllFavourite(long courtType);
    }
}
