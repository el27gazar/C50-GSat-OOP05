using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_5
{
    public class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            if (shipment != null)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }
            
        }

        public void PrintInsurance(IInsurable shipment)
        {
            if (shipment != null)
            {
                Console.WriteLine($"Insurance Cost: {shipment.CalculateInsurance()} EGP");
            }
        }
    }
}
