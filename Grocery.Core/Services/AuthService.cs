using Grocery.Core.Helpers;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;

namespace Grocery.Core.Services
{
    public class AuthService : IAuthService
    {
        private readonly IClientService _clientService;

        public AuthService(IClientService clientService)
        {
            _clientService = clientService;
        }

        public Client? Login(string email, string password)
        {
            // 1. Haal de client op met dit e-mailadres
            var client = _clientService.Get(email);

            if (client == null)
                return null;

            // 2. Controleer het wachtwoord met de helper
            bool isValid = PasswordHelper.VerifyPassword(password, client.Password);

            // 3. Als correct, return client, anders null
            return isValid ? client : null;
        }
    }
}

