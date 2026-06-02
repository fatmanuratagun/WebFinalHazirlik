using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.SignalR;

namespace FinalCalisma.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Username { get; set; } //username

        public string Password { get; set; }
        public string Role { get; set; }

    }
}
