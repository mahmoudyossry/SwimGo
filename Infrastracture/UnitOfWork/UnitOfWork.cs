using Microsoft.AspNetCore.Identity;
using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Authorization;
using SwimGo.Core.Repositories;
using SwimGo.Core.Repositories.Base;
using SwimGo.Core.UnitOfWork;
using SwimGo.Infrastructure.Data;
using SwimGo.Core.Global;
using SwimGo.Infrastructure.Identity;
using SwimGo.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Infrastructure.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SwimGoContext context;

        public IPermissionRepository Permission { get; }
        public INotificationRepository Notification { get; }
        public IClubRepository Club { get; }
        public ICoachRepository Coach { get; }
        public ICoachCardRepository CoachCard { get; }
        public IRentLaneRepository RentLane { get; }
        public IPlayerRepository Player { get; }
        public ICourseRepository Course { get; }
        public ISubscriptionRepository Subscription { get; }
        public IPaymentRepository Payment { get; }
        public IConversationRepository Conversation { get; }
        public IRepository<SubscriptionSession> SubscriptionSession { get; }

        public UnitOfWork(SwimGoContext _context
            , IPermissionRepository Permission
            , INotificationRepository Notification
            , IClubRepository Club
            , ICoachRepository Coach
            , ICoachCardRepository CoachCard
            , IRentLaneRepository RentLane
            , IPlayerRepository Player
            , ICourseRepository Course
            , ISubscriptionRepository Subscription
            , IPaymentRepository Payment
            , IConversationRepository Conversation
            , IRepository<SubscriptionSession> SubscriptionSession
            )
        {
            context = _context;

            this.Permission = Permission;
            this.Notification = Notification;
            this.Club = Club;
            this.Coach = Coach;
            this.CoachCard = CoachCard;
            this.RentLane = RentLane;
            this.Player = Player;
            this.Course = Course;
            this.Subscription = Subscription;
            this.Payment = Payment;
            this.Conversation = Conversation;
            this.SubscriptionSession = SubscriptionSession;
        }

        public async Task<int> CompleteAsync()
        {
            try
            {
                return await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                RollbackTran();
                throw ex;
            }

        }

        public object GetRepositoryByName(string name)
        {
            Type type = this.GetType();
            PropertyInfo info = type.GetProperty(name);
            if (info == null)
                throw new AppException(ExceptionEnum.PropertyNotAccess, name, type.FullName);
            //type.FullName, String.Format("A property called {0} can't be accessed for type {1}.", name));

            return info.GetValue(this, null);
        }

        public void BeginTran()
        {
            context.Database.BeginTransaction();
        }

        public void CommitTran()
        {
            context.Database.CommitTransaction();
        }

        public void RollbackTran()
        {
            var transaction = context.Database.CurrentTransaction;
            if (transaction != null)
                context.Database.RollbackTransaction();
        }
    }
}
