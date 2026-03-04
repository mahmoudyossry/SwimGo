using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwimGo.Core
{
    public class AppSettingsConfiguration
    {
        public ConnectionStrings ConnectionStrings { get; set; }
        public JWT JWT { get; set; }
        public AttachmentSettings AttachmentSettings { get; set; }
        public EnvironmentSettings EnvironmentSettings { get; set; }
        public EmailSettings EmailSettings { get; set; }
        public string AppLink { get; set; }
        public string BaseUrl { get; set; }
        public string FrontUrl { get; set; }
        public string AndroidStoreUrl { get; set; }
        public string IosStoreUrl { get; set; }
        public string DownloadAppPageUrl { get; set; }

    }
    public class ConnectionStrings
    {
        public string SwimGoDB { get; set; }

    }
    public class AttachmentSettings
    {
        public string TempAttachment { get; set; }
        public string ActualAttachment { get; set; }
    }
    public class EnvironmentSettings
    {
        public bool EnableSwagger { get; set; }
    }
    public class JWT
    {
        public string Audience { get; set; }
        public string Issuer { get; set; }
        public string SecretKey { get; set; }
    }
    public class EmailSettings
    {
        public string MailServer { get; set; }
        public string SenderName { get; set; }
        public string Sender { get; set; }
        public string Password { get; set; }
        public bool IsEnableSSL { get; set; }
        public int MailPort { get; set; }
    }
}
