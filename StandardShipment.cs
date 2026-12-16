using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05
{
    public class StandardShipment : Shipment
    {
        public override string ShipmentType => "Standard";

        public StandardShipment(string trackingCode, double weight, DeliveryAddress address)
            : base(trackingCode, weight, address)
        {
            Console.WriteLine("Standard Shipment Created");
        }

        public override double CalculateEstimatedCost() => Weight * 10;
    }

    public class ExpressShipment : Shipment
    {
        public override string ShipmentType => "Express";

        public ExpressShipment(string trackingCode, double weight, DeliveryAddress address)
            : base(trackingCode, weight, address)
        {
            Console.WriteLine("Express Shipment Created");
        }

        public override double CalculateEstimatedCost() => (Weight * 15) + 50;
    }

    public class InternationalShipment : Shipment
    {
        public override string ShipmentType => "International";

        public InternationalShipment(string trackingCode, double weight, DeliveryAddress address)
            : base(trackingCode, weight, address)
        {
            Console.WriteLine("International Shipment Created");
        }

        public override double CalculateEstimatedCost() => (Weight * 25) + 150;
    }
}
