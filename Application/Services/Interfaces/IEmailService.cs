namespace SwimGo.Application.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string email, string subject, string htmlMessage);
        void QueueEmail(string toAddress, string subject, string htmlMessage);
        //void SendEmailUsingSendGrid(string EmTo, string EmSubj, string EmMsg);
        //void SendEmaiWithFilelUsingSendGrid(string EmTo, string EmSubj, string EmMsg, List<string> files);
    }

}