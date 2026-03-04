using System;
namespace SwimGo.Core.Helper
{
	public class EgyptDateTime
	{

        public static DateTime GetCurrentEgDateTime()
        {
            DateTime utcNow = DateTime.UtcNow;

            // Define the time zone for Egypt
            TimeZoneInfo egyptTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");

            // Convert UTC time to Egypt time
            DateTime egyptTime = TimeZoneInfo.ConvertTimeFromUtc(utcNow, egyptTimeZone);
            return egyptTime;
        }
    }
}

