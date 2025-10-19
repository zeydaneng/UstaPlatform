// Request.cs
using System;

namespace UstaPlatform.Domain
{
    public class Request
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Description { get; init; }
        public DateOnly PreferredDate { get; init; }
        public string Location { get; init; }
        public string RequiredSpecialty { get; init; }
        public decimal BasePrice { get; init; } // تقدير مبدئي

        public Citizen RequestedBy { get; init; }

        public Request(string description, DateOnly date, string location, string specialty, decimal basePrice, Citizen requestedBy)
        {
            Description = description;
            PreferredDate = date;
            Location = location;
            RequiredSpecialty = specialty;
            BasePrice = basePrice;
            RequestedBy = requestedBy ?? throw new ArgumentNullException(nameof(requestedBy));
        }

        public override string ToString() => $"{Description} for {RequestedBy.FullName} on {PreferredDate}";
    }
}
