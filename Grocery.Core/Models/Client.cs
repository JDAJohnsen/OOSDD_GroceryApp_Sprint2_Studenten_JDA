
namespace Grocery.Core.Models
{
    public partial class Client : Model
    {
        public string EmailAddress { get; set; }   // Property i.p.v. private field
        public string Password { get; set; }       // Property met hoofdletter P

        public Client(int id, string name, string emailAddress, string password)
            : base(id, name)
        {
            EmailAddress = emailAddress;
            Password = password;
        }
    }
}
