using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.DTO.Responses
{
    public class UserDetailsResponse
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public bool IsEmailConfirmed { get; set; }
        public bool IsBlocked { get; set; }

        public string? PhoneNumber { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public DateTimeOffset? LockOutEnd { get; set; }
        public int AccessFailedCount { get; set; }

        public DateTimeOffset? BlockedUntil { get; set; }
        public string? BlockReason { get; set; }
    }
}
