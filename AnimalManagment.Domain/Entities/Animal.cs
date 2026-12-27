using AnimalManagment.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace AnimalManagment.Domain.Entities
{
    public class Animal
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public int Age { get; private set; }
        public double Weight { get; private set; }
        public AnimalColor Color { get; private set; }
        public AnimalGender Gender { get; private set; }
        public bool IsActive { get; private set; } = true;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; private set; }

        [Timestamp]
        public byte[] RowVersion { get; private set; } = [];
        public string CreatedByUserId { get; set; } = string.Empty; 



        public Animal(string name, int age, double weight, AnimalColor color, AnimalGender gender)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException("Animal name can not be empty.");
            if (age < 0)
                throw new ArgumentOutOfRangeException(nameof(age));
            if (weight <= 0)
                throw new ArgumentOutOfRangeException(nameof(age));
            if (!Enum.IsDefined(color))
                throw new ArgumentException("Invalid animal color.");
            if (!Enum.IsDefined(gender))
                throw new ArgumentException("Invalid animal gender.");

            Name = name.Trim();
            Age = age;
            Weight = weight;
            Color = color;
            Gender = gender;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;

        }

        public void Update(string name, int age, double weight, AnimalColor color, AnimalGender gender)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException("Animal name can not be empty.");
            if (age < 0)
                throw new ArgumentOutOfRangeException(nameof(age));
            if (weight <= 0)
                throw new ArgumentOutOfRangeException(nameof(age));
            if (!Enum.IsDefined(color))
                throw new ArgumentException("Invalid animal color.");
            if (!Enum.IsDefined(gender))
                throw new ArgumentException("Invalid animal gender.");

            if (!IsActive)
                IsActive = true;

            Name = name;
            Age = age;
            Weight = weight;
            Color = color;
            Gender = gender;

            UpdatedAt = DateTime.UtcNow;
        }

        public void Close()
        {
            if (!IsActive)
            {
                return;
            }

            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Reopen()
        {
            if (IsActive)
                throw new InvalidOperationException("Animal is already active.");

            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
