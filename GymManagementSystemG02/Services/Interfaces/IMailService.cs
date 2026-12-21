using GymManagementSystemG02.Models;

namespace GymManagementSystemG02.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmailAsync(Email email, CancellationToken ct = default);
    }
}
