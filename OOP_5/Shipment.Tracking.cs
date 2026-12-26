using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_5
{
    public abstract partial class Shipment
    {
        private string trackingStatus = "Ready";

        public string TrackingStatus => trackingStatus;

        public string GetTrackingStatus() => $"Shipment {TrackingCode} is {trackingStatus}.";

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                return;

            trackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);   // partial method call
        }

        // Partial method declaration 
        partial void OnTrackingStatusChanged(string newStatus);
    }

}
