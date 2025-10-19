// Usta.cs
using System;

namespace UstaPlatform.Domain
{
    public class Usta
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Name { get; init; }
        public string Specialty { get; init; } // e.g., "Plumbing"
        public double Rating { get; set; } // e.g., 4.7
        public int CurrentLoad { get; set; } // عدد المهام المعيّنة حاليا

        public Usta(string name, string specialty)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Specialty = specialty ?? throw new ArgumentNullException(nameof(specialty));
        }

        public override string ToString() => $"{Name} ({Specialty}) - Rating: {Rating}, Load: {CurrentLoad}";
    }
}

