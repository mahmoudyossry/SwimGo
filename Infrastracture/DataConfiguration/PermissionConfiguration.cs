using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SwimGo.Core.Entities.Authorization;

namespace SwimGo.Infrastructure.DataConfiguration
{
    public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            builder.ToTable("Permissions");
            builder.HasData
            (
               new Permission()
               {
                   Id = 1,
                   Name = "Role",
                   Desc = "Role",
                   CategoryName = "Auth",
                   Show = true
               },
                new Permission()
                {
                    Id = 2,
                    Name = "Role.Create",
                    Desc = "Role.Create",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 3,
                    Name = "Role.Delete",
                    Desc = "Role.Delete",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 4,
                    Name = "Role.Update",
                    Desc = "Role.Update",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 5,
                    Name = "User",
                    Desc = "User",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 6,
                    Name = "User.Create",
                    Desc = "User.Create",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 7,
                    Name = "User.Update",
                    Desc = "User.Update",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 8,
                    Name = "User.Delete",
                    Desc = "User.Delete",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 9,
                    Name = "User.Stop",
                    Desc = "User.Stop",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 10,
                    Name = "User.Active",
                    Desc = "User.Active",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 11,
                    Name = "Academy",
                    Desc = "Academy",
                    CategoryName = "Academies",
                    Show = true
                },
                new Permission()
                {
                    Id = 12,
                    Name = "Academy.Create",
                    Desc = "Academy.Create",
                    CategoryName = "Academies",
                    Show = true
                },
                new Permission()
                {
                    Id = 13,
                    Name = "Academy.Update",
                    Desc = "Academy.Update",
                    CategoryName = "Academies",
                    Show = true
                },
                new Permission()
                {
                    Id = 14,
                    Name = "Academy.Delete",
                    Desc = "Academy.Delete",
                    CategoryName = "Academies",
                    Show = true
                },
                 new Permission()
                 {
                     Id = 49,
                     Name = "Booking",
                     Desc = "Booking",
                     CategoryName = "Bookings",
                     Show = true
                 },
                new Permission()
                {
                    Id = 15,
                    Name = "Booking.Create",
                    Desc = "Booking.Create",
                    CategoryName = "Bookings",
                    Show = true
                },
                new Permission()
                {
                    Id = 16,
                    Name = "Booking.Update",
                    Desc = "Booking.Update",
                    CategoryName = "Bookings",
                    Show = true
                },
                new Permission()
                {
                    Id = 17,
                    Name = "Booking.Delete",
                    Desc = "Booking.Delete",
                    CategoryName = "Bookings",
                    Show = true
                },
                new Permission()
                {
                    Id = 18,
                    Name = "Booking.AddPayment",
                    Desc = "Booking.AddPayment",
                    CategoryName = "Bookings",
                    Show = true
                },
                new Permission()
                {
                    Id = 19,
                    Name = "Booking.Refund",
                    Desc = "Booking.Refund",
                    CategoryName = "Bookings",
                    Show = true
                },
                new Permission()
                {
                    Id = 20,
                    Name = "Booking.ChangeFixing",
                    Desc = "Booking.ChangeFixing",
                    CategoryName = "Bookings",
                    Show = true
                },
                new Permission()
                {
                    Id = 21,
                    Name = "Booking.Cancel",
                    Desc = "Booking.Cancel",
                    CategoryName = "Bookings",
                    Show = true
                },
                new Permission()
                {
                    Id = 22,
                    Name = "Booking.Confirm",
                    Desc = "Booking.Confirm",
                    CategoryName = "Bookings",
                    Show = true
                },
                new Permission()
                {
                    Id = 23,
                    Name = "Booking.Discount",
                    Desc = "Booking.Discount",
                    CategoryName = "Bookings",
                    Show = true
                },
                new Permission()
                {
                    Id = 24,
                    Name = "Club",
                    Desc = "Club",
                    CategoryName = "Clubs",
                    Show = true
                },
                new Permission()
                {
                    Id = 25,
                    Name = "Club.Create",
                    Desc = "Club.Create",
                    CategoryName = "Clubs",
                    Show = true
                },
                new Permission()
                {
                    Id = 26,
                    Name = "Club.Update",
                    Desc = "Club.Update",
                    CategoryName = "Clubs",
                    Show = true
                },
                new Permission()
                {
                    Id = 27,
                    Name = "Club.Delete",
                    Desc = "Club.Delete",
                    CategoryName = "Clubs",
                    Show = true
                },
                new Permission()
                {
                    Id = 28,
                    Name = "Court",
                    Desc = "Court",
                    CategoryName = "Clubs",
                    Show = true
                },
                new Permission()
                {
                    Id = 29,
                    Name = "Court.Create",
                    Desc = "Court.Create",
                    CategoryName = "Clubs",
                    Show = true
                },
                new Permission()
                {
                    Id = 30,
                    Name = "Court.Update",
                    Desc = "Court.Update",
                    CategoryName = "Clubs",
                    Show = true
                },
                new Permission()
                {
                    Id = 31,
                    Name = "Court.Delete",
                    Desc = "Court.Delete",
                    CategoryName = "Clubs",
                    Show = true
                },
                new Permission()
                {
                    Id = 32,
                    Name = "Court.Favourite",
                    Desc = "Court.Favourite",
                    CategoryName = "Clubs",
                    Show = true
                },
                new Permission()
                {
                    Id = 33,
                    Name = "Report",
                    Desc = "Report",
                    CategoryName = "Reports",
                    Show = true
                },
                new Permission()
                {
                    Id = 34,
                    Name = "Report.Blocks",
                    Desc = "Report.Blocks",
                    CategoryName = "Reports",
                    Show = true
                },
                new Permission()
                {
                    Id = 35,
                    Name = "Report.Transactions",
                    Desc = "Report.Transactions",
                    CategoryName = "Reports",
                    Show = true
                },
                new Permission()
                {
                    Id = 36,
                    Name = "Report.OnlineBooking",
                    Desc = "Report.OnlineBooking",
                    CategoryName = "Reports",
                    Show = true
                },
                new Permission()
                {
                    Id = 37,
                    Name = "Review",
                    Desc = "Review",
                    CategoryName = "Reviews",
                    Show = true
                },
                new Permission()
                {
                    Id = 38,
                    Name = "Review.Create",
                    Desc = "Review.Create",
                    CategoryName = "Reviews",
                    Show = true
                },
                new Permission()
                {
                    Id = 39,
                    Name = "Staff",
                    Desc = "Staff",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 40,
                    Name = "Staff.Create",
                    Desc = "Staff.Create",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 41,
                    Name = "Staff.Update",
                    Desc = "Staff.Update",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 42,
                    Name = "Staff.Delete",
                    Desc = "Staff.Delete",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 43,
                    Name = "Staff.Stop",
                    Desc = "Staff.Stop",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 44,
                    Name = "Staff.Active",
                    Desc = "Staff.Active",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 45,
                    Name = "SystemValues.SwimGoFees",
                    Desc = "SystemValues.SwimGoFees",
                    CategoryName = "SystemValues",
                    Show = true
                },
                new Permission()
                {
                    Id = 46,
                    Name = "PlayerWallet",
                    Desc = "PlayerWallet",
                    CategoryName = "Wallet",
                    Show = true
                },
                new Permission()
                {
                    Id = 47,
                    Name = "PlayerWallet.Balance",
                    Desc = "PlayerWallet.Balance",
                    CategoryName = "Wallet",
                    Show = true
                },
                new Permission()
                {
                    Id = 48,
                    Name = "PlayerWallet.WalletLog",
                    Desc = "PlayerWallet.WalletLog",
                    CategoryName = "Wallet",
                    Show = true
                },
                new Permission()
                {
                    Id = 51,
                    Name = "WalletRequest",
                    Desc = "WalletRequest",
                    CategoryName = "Wallet",
                    Show = true
                },
                new Permission()
                {
                    Id = 52,
                    Name = "WalletRequest.Players",
                    Desc = "WalletRequest.Players",
                    CategoryName = "Wallet",
                    Show = true
                },
                new Permission()
                {
                    Id = 53,
                    Name = "WalletRequest.Create",
                    Desc = "WalletRequest.Create",
                    CategoryName = "Wallet",
                    Show = true
                },
                new Permission()
                {
                    Id = 54,
                    Name = "WalletRequest.Approve",
                    Desc = "WalletRequest.Approve",
                    CategoryName = "Wallet",
                    Show = true
                },
                new Permission()
                {
                    Id = 55,
                    Name = "WalletRequest.Reject",
                    Desc = "WalletRequest.Reject",
                    CategoryName = "Wallet",
                    Show = true
                },
                new Permission()
                {
                    Id = 50,
                    Name = "Report.ClubPerformance",
                    Desc = "Report.ClubPerformance",
                    CategoryName = "Reports",
                    Show = true
                }
                ,
                new Permission()
                {
                    Id = 56,
                    Name = "Permission",
                    Desc = "Permission",
                    CategoryName = "Auth",
                    Show = true
                },
                new Permission()
                {
                    Id = 57,
                    Name = "Club.Browse",
                    Desc = "Club.Browse",
                    CategoryName = "Clubs",
                    Show = true
                },
                new Permission()
                {
                    Id = 58,
                    Name = "Booking.CancelDiscount",
                    Desc = "Booking.CancelDiscount",
                    CategoryName = "Bookings",
                    Show = true
                }, new Permission()
                {
                    Id = 59,
                    Name = "Booking.Player",
                    Desc = "Booking.Player",
                    CategoryName = "Bookings",
                    Show = true
                }, new Permission()
                {
                    Id = 60,
                    Name = "Booking.PlayerCreate",
                    Desc = "Booking.PlayerCreate",
                    CategoryName = "Bookings",
                    Show = true
                }, new Permission()
                {
                    Id = 61,
                    Name = "Booking.JoinTeam",
                    Desc = "Booking.JoinTeam",
                    CategoryName = "Bookings",
                    Show = true
                }, new Permission()
                {
                    Id = 62,
                    Name = "User.GeneratePassword",
                    Desc = "User.GeneratePassword",
                    CategoryName = "Auth",
                    Show = true
                }, new Permission()
                {
                    Id = 63,
                    Name = "Academy.AddPayment",
                    Desc = "Academy.AddPayment",
                    CategoryName = "Academies",
                    Show = true
                }, new Permission()
                {
                    Id = 64,
                    Name = "Academy.Refund",
                    Desc = "Academy.Refund",
                    CategoryName = "Academies",
                    Show = true
                }, new Permission()
                {
                    Id = 65,
                    Name = "Academy.Cancel",
                    Desc = "Academy.Cancel",
                    CategoryName = "Academies",
                    Show = true
                }, new Permission()
                {
                    Id = 66,
                    Name = "Academy.Confirm",
                    Desc = "Academy.Confirm",
                    CategoryName = "Academies",
                    Show = true
                }, new Permission()
                {
                    Id = 67,
                    Name = "Booking.ConfirmFixedAmount",
                    Desc = "Booking.ConfirmFixedAmount",
                    CategoryName = "Bookings",
                    Show = true
                }, new Permission()
                {
                    Id = 68,
                    Name = "Booking.HoldFixedBookingOnce",
                    Desc = "Booking.HoldFixedBookingOnce",
                    CategoryName = "Bookings",
                    Show = true
                }, new Permission()
                {
                    Id = 69,
                    Name = "Booking.ReceiveNewOnlineBookingMail",
                    Desc = "Booking.ReceiveNewOnlineBookingMail",
                    CategoryName = "Bookings",
                    Show = true
                }, new Permission()
                {
                    Id = 70,
                    Name = "AppAcademy",
                    Desc = "AppAcademy",
                    CategoryName = "Academies",
                    Show = true
                },
                new Permission()
                {
                    Id = 71,
                    Name = "AppAcademy.Create",
                    Desc = "AppAcademy.Create",
                    CategoryName = "Academies",
                    Show = true
                },
                new Permission()
                {
                    Id = 72,
                    Name = "AppAcademy.Update",
                    Desc = "AppAcademy.Update",
                    CategoryName = "Academies",
                    Show = true
                },
                new Permission()
                {
                    Id = 73,
                    Name = "AppAcademy.Delete",
                    Desc = "AppAcademy.Delete",
                    CategoryName = "Academies",
                    Show = true
                }, new Permission()
                {
                    Id = 74,
                    Name = "PromoCode",
                    Desc = "PromoCode",
                    CategoryName = "Discounts",
                    Show = true
                },
                new Permission()
                {
                    Id = 75,
                    Name = "PromoCode.Create",
                    Desc = "PromoCode.Create",
                    CategoryName = "Discounts",
                    Show = true
                },
                new Permission()
                {
                    Id = 76,
                    Name = "PromoCode.Update",
                    Desc = "PromoCode.Update",
                    CategoryName = "Discounts",
                    Show = true
                },
                new Permission()
                {
                    Id = 77,
                    Name = "PromoCode.Delete",
                    Desc = "PromoCode.Delete",
                    CategoryName = "Discounts",
                    Show = true
                },
                new Permission()
                {
                    Id = 78,
                    Name = "Booking.FastCreate",
                    Desc = "Booking.FastCreate",
                    CategoryName = "Bookings",
                    Show = true
                },
               new Permission()
               {
                   Id = 79,
                   Name = "Tournament",
                   Desc = "Tournament",
                   CategoryName = "Tournament",
                   Show = true
               },
                new Permission()
                {
                    Id = 80,
                    Name = "Tournament.Create",
                    Desc = "Tournament.Create",
                    CategoryName = "Tournament",
                    Show = true
                },
                new Permission()
                {
                    Id = 81,
                    Name = "Tournament.Update",
                    Desc = "Tournament.Update",
                    CategoryName = "Tournament",
                    Show = true
                },
                new Permission()
                {
                    Id = 82,
                    Name = "Tournament.ProcessNextStage",
                    Desc = "Tournament.ProcessNextStage",
                    CategoryName = "Tournament",
                    Show = true
                },
                new Permission()
                {
                    Id = 83,
                    Name = "Tournament.Delete",
                    Desc = "Tournament.Delete",
                    CategoryName = "Tournament",
                    Show = true
                },
                new Permission()
                {
                    Id = 84,
                    Name = "Tournament.SubmitJoinRequests",
                    Desc = "Tournament.SubmitJoinRequests",
                    CategoryName = "Tournament",
                    Show = true
                },
                new Permission()
                {
                    Id = 85,
                    Name = "Tournament.JoinRequests",
                    Desc = "Tournament.JoinRequests",
                    CategoryName = "Tournament",
                    Show = true
                },
                new Permission()
                {
                    Id = 86,
                    Name = "Tournament.ApproveJoinRequests",
                    Desc = "Tournament.ApproveJoinRequests",
                    CategoryName = "Tournament",
                    Show = true
                },
                new Permission()
                {
                    Id = 87,
                    Name = "Tournament.RejectJoinRequests",
                    Desc = "Tournament.RejectJoinRequests",
                    CategoryName = "Tournament",
                    Show = true
                },
                new Permission()
                {
                    Id = 88,
                    Name = "Tournament.CreateMatch",
                    Desc = "Tournament.CreateMatch",
                    CategoryName = "Tournament",
                    Show = true
                },
                new Permission()
                {
                    Id = 89,
                    Name = "Tournament.UpdateMatch",
                    Desc = "Tournament.UpdateMatch",
                    CategoryName = "Tournament",
                    Show = true
                },
                new Permission()
                {
                    Id = 90,
                    Name = "Tournament.DeleteMatch",
                    Desc = "Tournament.DeleteMatch",
                    CategoryName = "Tournament",
                    Show = true
                },
                new Permission()
                {
                    Id = 91,
                    Name = "Tournament.SubmitMatchScore",
                    Desc = "Tournament.SubmitMatchScore",
                    CategoryName = "Tournament",
                    Show = true
                },
                new Permission()
                {
                    Id = 92,
                    Name = "Tournament.CreateTeam",
                    Desc = "Tournament.CreateTeam",
                    CategoryName = "Tournament",
                    Show = true
                },
                new Permission()
                {
                    Id = 93,
                    Name = "Tournament.UpdateTeam",
                    Desc = "Tournament.UpdateTeam",
                    CategoryName = "Tournament",
                    Show = true
                },
                new Permission()
                {
                    Id = 94,
                    Name = "Tournament.JoinTeam",
                    Desc = "Tournament.JoinTeam",
                    CategoryName = "Tournament",
                    Show = true
                },
                new Permission()
                {
                    Id = 95,
                    Name = "Tournament.DeleteTeam",
                    Desc = "Tournament.DeleteTeam",
                    CategoryName = "Tournament",
                    Show = true
                },
                new Permission()
                {
                    Id = 96,
                    Name = "Booking.ConfirmAvailableSlot",
                    Desc = "Booking.ConfirmAvailableSlot",
                    CategoryName = "Bookings",
                    Show = true
                }
            );
        }
    }
}