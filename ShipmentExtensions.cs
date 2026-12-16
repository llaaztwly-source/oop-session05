using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            return $"{shipment.TrackingCode} | {shipment.ShipmentType} | {shipment.Weight} KG | {shipment.GetTrackingStatus()}";
        }
        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.GetTrackingStatus().Equals("Delivered", StringComparison.OrdinalIgnoreCase);
        }
    }
}
