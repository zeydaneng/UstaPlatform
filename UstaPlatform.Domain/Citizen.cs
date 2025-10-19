// Citizen.cs
using System;

namespace UstaPlatform.Domain
{
    public class Citizen
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string FullName { get; init; }
        public string Address { get; init; }

        public Citizen(string fullName, string address)
        {
            FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
            Address = address ?? throw new ArgumentNullException(nameof(address));
        }

        public override string ToString() => $"{FullName} - {Address}";
    }
}
