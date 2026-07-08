using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Authorization;
using SwimGo.Core.Repositories;
using SwimGo.Core.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core.UnitOfWork
{
    public interface IUnitOfWork
    {
        IPermissionRepository Permission { get; }       
        INotificationRepository Notification { get; }
        IClubRepository Club { get; }
        ICoachRepository Coach { get; }
        ICoachCardRepository CoachCard { get; }
        IRentLaneRepository RentLane { get; }
        IPlayerRepository Player { get; }
        ICourseRepository Course { get; }
        ISubscriptionRepository Subscription { get; }
        IConversationRepository Conversation { get; }
        IPaymentRepository Payment { get; }
        IRepository<SubscriptionSession> SubscriptionSession { get; }
        
        Task<int> CompleteAsync();

        void BeginTran();

        void CommitTran();

        void RollbackTran();

        object GetRepositoryByName(string name);
    }
}
