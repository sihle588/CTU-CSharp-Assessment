using System;
using System.Collections.Generic;

namespace EmfuleniMunicipalityApp
{
    class Program
    {
        static void Main(string[] args)
        {
            UtilitiesManager manager = new UtilitiesManager();
            List<Resident> residents = new List<Resident>();
            List<ServiceRequest> requests = new List<ServiceRequest>();

            Console.WriteLine("=== Welcome to Emfuleni Municipality Service Desk ===");

            int residentCount = GetValidInt("\nHow many residents do you want to register? ");

            // Capture resident details
            for (int i = 0; i < residentCount; i++)
            {
                Console.WriteLine($"\nResident {i + 1}");

                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Address: ");
                string address = Console.ReadLine();

                Console.Write("Account Number: ");
                string accountNumber = Console.ReadLine();

                double usage = GetValidDouble("Monthly Utility Usage (kWh or litres): ");

                residents.Add(new Resident(name, address, accountNumber, usage));
            }

            int requestCount = GetValidInt("\nHow many service requests do you want to log? ");

            // Capture service requests
            for (int i = 0; i < requestCount; i++)
            {
                Console.WriteLine($"\nService Request {i + 1}");

                int residentIndex;
                while (true)
                {
                    residentIndex = GetValidInt("Select resident by number (1 to " + residents.Count + "): ") - 1;
                    if (residentIndex >= 0 && residentIndex < residents.Count)
                        break;

                    Console.WriteLine("Invalid resident selection.");
                }

                Console.Write("Request Type (e.g. Water Outage, Burst Pipe): ");
                string type = Console.ReadLine();

                int priority = GetValidInt("Priority Level (1–5): ");
                int severity = GetValidInt("Severity Level (1–10): ");
                int hours = GetValidInt("Estimated Resolution Hours: ");

                requests.Add(new ServiceRequest(
                    residents[residentIndex],
                    type,
                    priority,
                    severity,
                    hours
                ));
            }

            ServiceRequest highest = null;
            int highestUrgency = 0;

            // Process requests
            foreach (var req in requests)
            {
                int urgency = manager.CalculateUrgency(req);
                int adjusted = manager.CalculateAdjustedResolution(req);
                int impact = manager.CalculateHouseholdImpact(req);

                Console.WriteLine("\n=== Service Report ===");
                Console.WriteLine("Resident: " + req.Resident.Name);
                Console.WriteLine("Service Type: " + req.RequestType);
                Console.WriteLine("Urgency Score: " + urgency);
                Console.WriteLine("Adjusted Resolution: " + adjusted + " hours");
                Console.WriteLine("Household Impact Score: " + impact);

                if (urgency > highestUrgency)
                {
                    highestUrgency = urgency;
                    highest = req;
                }
            }

            // Final summary
            Console.WriteLine("\n=== FINAL MUNICIPAL SUMMARY ===");

            if (highest != null)
            {
                Console.WriteLine("Resident: " + highest.Resident.Name);
                Console.WriteLine("Service Type: " + highest.RequestType);
                Console.WriteLine("Urgency Score: " + highestUrgency);
                Console.WriteLine("Adjusted Resolution: " +
                    manager.CalculateAdjustedResolution(highest) + " hours");
                Console.WriteLine("Household Impact Score: " +
                    manager.CalculateHouseholdImpact(highest));
            }
            else
            {
                Console.WriteLine("No service requests were logged.");
            }

            Console.WriteLine("\nThank you for using the Emfuleni Municipality Service Desk.");
            Console.ReadKey();
        }

        // ===== INPUT VALIDATION METHODS =====

        static int GetValidInt(string message)
        {
            int value;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }
        }

        static double GetValidDouble(string message)
        {
            double value;
            while (true)
            {
                Console.Write(message);
                if (double.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }
        }
    }
}



