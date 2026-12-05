using System;

namespace Lab06_24_59783_3_i
{
    public class Bike : Vehicle
    {
        private int engineCC;

        public Bike(string regNo, string model, decimal dailyRate, int engineCC, bool isAvailable = true)
            : base(regNo, model, dailyRate, isAvailable)
        {
            EngineCC = engineCC;
        }

        public int EngineCC
        {
            get { return engineCC; }
            set
            {
                if (value < 50 || value > 2000)
                    throw new ArgumentException("Engine CC must be between 50 and 2000.");
                engineCC = value;
            }
        }

        public override string Type { get { return "Bike"; } }
        public override string Details { get { return EngineCC + " cc"; } }

        // POLYMORPHISM: 10% discount for 7 or more days
        public override decimal RentFor(int days)
        {
            decimal total = base.RentFor(days);
            if (days >= 7)
                total *= 0.90m;
            return total;
        }
    }
}
