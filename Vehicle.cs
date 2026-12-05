using System;

namespace Lab06_24_59783_3_i
{
    // ABSTRACTION: you cannot write new Vehicle(...); only Car or Bike can be created.
    public abstract class Vehicle
    {
        // ENCAPSULATION: private fields, public properties with validation
        private string regNo;
        private string model;
        private decimal dailyRate;

        protected Vehicle(string regNo, string model, decimal dailyRate, bool isAvailable = true)
        {
            RegNo = regNo;
            Model = model;
            DailyRate = dailyRate;
            IsAvailable = isAvailable;
        }

        public string RegNo
        {
            get { return regNo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Registration number is required.");
                regNo = value.Trim().ToUpper();
            }
        }

        public string Model
        {
            get { return model; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Model is required.");
                model = value.Trim();
            }
        }

        public decimal DailyRate
        {
            get { return dailyRate; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Daily rate must be greater than 0.");
                dailyRate = value;
            }
        }

        public bool IsAvailable { get; set; }

        // abstract: every child MUST provide these
        public abstract string Type { get; }
        public abstract string Details { get; }

        // virtual: child MAY override
        public virtual decimal RentFor(int days)
        {
            if (days <= 0)
                throw new ArgumentException("Days must be at least 1.");
            return DailyRate * days;
        }
    }
}
