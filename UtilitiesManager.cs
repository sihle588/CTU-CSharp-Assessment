using System.Collections.Generic;
using System.Linq;

namespace EmfuleniMunicipalityApp
{
    class UtilitiesManager
    {
        public int CalculateUrgency(ServiceRequest request)
        {
            return request.PriorityLevel * request.SeverityLevel * 2;
        }

        public int CalculateAdjustedResolution(ServiceRequest request)
        {
            return request.EstimatedHours + (request.PriorityLevel * 2);
        }

        public int CalculateHouseholdImpact(ServiceRequest request)
        {
            return (int)request.Resident.MonthlyUsage * request.SeverityLevel;
        }
    }
}
