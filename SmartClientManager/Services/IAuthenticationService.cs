using SmartClientManager.Models;

namespace SmartClientManager.Services
{
    /// <summary>
    /// Contract for user registration, authentication, and role-based service authorization.
    /// </summary>
    public interface IAuthenticationService
    {
        User? CurrentUser { get; }
        bool IsAuthenticated { get; }

        User RegisterUser(string fullName, string username, string password, UserRole role);
        User? Login(string username, string password);
        bool TryLogin(string username, string password, out User? user, out string errorMessage);
        void Logout();

        void EnsureCanAddClients();
        void EnsureCanUpdateClients();
        void EnsureCanDeleteClients();
        void EnsureCanSearchClients();
        void EnsureCanPrintRecords();
        void EnsureCanManageFiles();
    }
}
