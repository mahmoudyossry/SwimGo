using Microsoft.AspNetCore.Identity;
using SwimGo.Core.Entities;
using SwimGo.Core.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SwimGo.Core.Global.Enum;

namespace SwimGo.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser, IApplicationUser
    {
        [MaxLength(250, ErrorMessage = "Name cannot be more than 250 charachters")]
        public string?FullName { get; set; }
        public string ExternalUserId { get; set; }
        public UserTypeEnum Type { get; set; }
        public string DeviceToken { get; set; }
        public string ?ImgProfilePath { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; }

        public ICollection<ApplicationRole> UserRoles { get; set; }
        public ICollection<UserClub> UserClubs { get; set; }
        public ICollection<Conversation> Conversations { get; set; }
        public ICollection<ConversationMessage> ConversationMessages { get; set; }
        public ICollection<SubscriptionSession> AttendanceSessions { get; set; }

    }
}
