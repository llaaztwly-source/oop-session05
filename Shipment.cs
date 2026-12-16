using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05
{

    public abstract partial class Shipment
    {
        public static int TotalShipmentsCreated;
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
        public string TrackingCode { get; set; }
        public double Weight { get; set; }
        public DeliveryAddress Address { get; set; }
        public abstract string ShipmentType { get; }
        protected Shipment(string trackingCode, double weight, DeliveryAddress address)
        {
            TrackingCode = trackingCode;
            Weight = weight;
            Address = address;
            _trackingStatus = "In Transit";
            TotalShipmentsCreated++;
        }
        public abstract double CalculateEstimatedCost();
        public virtual void PrintShipment()
        {
            Console.WriteLine($"[{TrackingCode}] {ShipmentType} | Weight: {Weight} KG | Address: {Address.City} | Status: {GetTrackingStatus()}");
        }
        public Shipment CopyShipment()
        {
            return DeepCopy();
        }
        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }
        public Shipment DeepCopy()
        {
            Shipment cloned = (Shipment)this.MemberwiseClone();
            if (this.Address != null)
            {
                cloned.Address = new DeliveryAddress(
                    this.Address.Street,
                    this.Address.City,
                    this.Address.Country
                );
            }
            return cloned;
        }
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}
