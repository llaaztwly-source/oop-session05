using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session05
{
    public abstract partial class Shipment
    {
        private string _trackingStatus;
        partial void OnTrackingStatusChanged(string newStatus);

        public string GetTrackingStatus()
        {
            return _trackingStatus;
        }
        public void UpdateTrackingStatus(string newStatus)
        {
            _trackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }
    }
}
