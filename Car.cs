using System;

namespace Lab06_24_59783_3_i
{
    // INHERITANCE: Car is a Vehicle
    public class Car : Vehicle
    {
        private int seats;

        public Car(string regNo, string model, decimal dailyRate, int seats, bool isAvailable = true)
            : base(regNo, model, dailyRate, isAvailable)
        {
            Seats = seats;
        }

        public int Seats
        {
            get { return seats; }
            set
            {
                if (value < 2 || value > 12)
                    throw new ArgumentException("Seats must be between 2 and 12.");
                seats = value;
            }
        }

        public override string Type { get { return "Car"; } }
        public override string Details { get { return Seats + " seats"; } }

        // POLYMORPHISM: +500 Tk/day if more than 5 seats
        public override decimal RentFor(int days)
        {
            decimal total = base.RentFor(days);
            if (Seats > 5)
                total += 500m * days;
            return total;
        }
    }
}
