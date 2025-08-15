using System;
using System.Collections.Generic;
using System.Linq;

namespace BusFareCalculator
{
    class FareRule
    {
        public double BaseRatePerKm { get; set; }
        public double PeakMultiplier { get; set; }
        public double OffPeakMultiplier { get; set; }
        public Dictionary<string, double> CategoryDiscounts { get; set; }

        // Constructor to set fare rules
        public FareRule(double baseRate, double peakMult, double offPeakMult)
        {
            BaseRatePerKm = baseRate;
            PeakMultiplier = peakMult;
            OffPeakMultiplier = offPeakMult;

            // Discounts as percentages (0.0 = no discount, 0.2 = 20% off)
            CategoryDiscounts = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
            {
                { "ADULT", 0.0 },
                { "STUDENT", 0.20 },
                { "SENIOR", 0.30 }
            };
        }

        // Get category discount
        public double GetCategoryDiscount(string category)
        {
            if (CategoryDiscounts.TryGetValue(category.ToUpper(), out double discount))
                return discount;
            return 0.0; // unknown category gets no discount
        }
    }

    class Program
    {
        static void Main()
        {
            // Set fare rules
            FareRule fareRule = new FareRule(baseRate: 10.0, peakMult: 1.5, offPeakMult: 1.0);

            // Read trip distance
            Console.Write("Enter trip distance (km): ");
            double distance = ReadPositiveDouble();

            // Read time slot
            string timeSlot;
            while (true)
            {
                Console.Write("Enter time slot (peak/off-peak): ");
                timeSlot = Console.ReadLine().Trim().ToLower();
                if (timeSlot == "peak" || timeSlot == "off-peak")
                    break;
                Console.WriteLine("Invalid time slot. Please enter 'peak' or 'off-peak'.");
            }

            // Read passenger type
            string passengerType;
            while (true)
            {
                Console.Write("Enter passenger type (adult/student/senior): ");
                passengerType = Console.ReadLine().Trim();
                if (!string.IsNullOrEmpty(passengerType))
                    break;
                Console.WriteLine("Invalid passenger type.");
            }

            // Read coupon codes
            Console.Write("Enter coupon codes (comma-separated, or leave blank): ");
            string couponInput = Console.ReadLine();
            string[] coupons = couponInput.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                          .Select(c => c.Trim().ToUpper())
                                          .ToArray();

            // Calculate fare
            double fare = CalculateFare(fareRule, distance, timeSlot, passengerType, coupons);

            Console.WriteLine($"\nFinal Fare: {fare:C2}");
        }

        // Calculates the final fare
        static double CalculateFare(FareRule rule, double distance, string timeSlot, string passengerType, string[] coupons)
        {
            // Base fare by distance
            double fare = distance * rule.BaseRatePerKm;

            // Apply time slot multiplier
            fare *= (timeSlot.ToLower() == "peak") ? rule.PeakMultiplier : rule.OffPeakMultiplier;

            // Apply passenger type discount
            double categoryDiscount = rule.GetCategoryDiscount(passengerType);
            fare *= (1 - categoryDiscount);

            // Apply best coupon discount
            double couponDiscount = GetBestCouponDiscount(coupons);
            fare *= (1 - couponDiscount);

            return fare;
        }

        // Parses coupons and returns the best discount
        static double GetBestCouponDiscount(string[] coupons)
        {
            // Example coupon table
            Dictionary<string, double> couponTable = new Dictionary<string, double>
            {
                { "SAVE10", 0.10 },
                { "SAVE20", 0.20 },
                { "VIP50", 0.50 }
            };

            double best = 0.0;
            foreach (var code in coupons)
            {
                if (couponTable.TryGetValue(code, out double discount))
                {
                    if (discount > best)
                        best = discount;
                }
            }
            return best;
        }

        // Validates positive double input
        static double ReadPositiveDouble()
        {
            double value;
            while (!double.TryParse(Console.ReadLine(), out value) || value <= 0)
            {
                Console.Write("Invalid input. Enter a positive number: ");
            }
            return value;
        }
    }
}
