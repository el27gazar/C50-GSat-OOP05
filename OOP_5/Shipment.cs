using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace OOP_5
{
    public abstract partial class Shipment:ITrackable
    {
        //public Shipment(string trackingCode)
        //{
        //    this.trackingCode = trackingCode;
        //    this.description = "Unknown";
        //    this.weight = 1;
        //    this.deliveryFee = 50;
        //    this.Destination = new DeliveryAddress();
        //}
        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            this.trackingCode = trackingCode;
            this.description = description;
            this.weight = weight;
            this.deliveryFee = deliveryFee;
            this.Destination = destination;
            totalShipmentsCreated++;
        }
        //static Constructor.
        static Shipment()
        {
            totalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }
        private string trackingCode = string.Empty;
        private string description = string.Empty;
        private double weight = 0;
        private decimal deliveryFee = 0;
        public DeliveryAddress Destination { get; set; }

        private static int totalShipmentsCreated;

        public static int TotalShipmentsCreated => totalShipmentsCreated;



        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(trackingCode))
                {
                    trackingCode = value;
                }

            }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }
        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        public abstract decimal EstimatedCost { get; }

        public abstract void PrintShipment();

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }
       
        
        public double WeightUpdate(double newWeight)
        {
            if (newWeight > 0)
            {
                Console.WriteLine($"Original Weight: {weight}");
                weight = newWeight;
                Console.WriteLine($"New Weight: {weight}");
                Console.WriteLine("Weight updated successfully.");
            }
            return weight;
        }
        //Updates the shipment weight after adding the extra packing weight.
        public double WeightUpdate( double extraPackingWeight,out string updateOldWeight)
        {
            if ( extraPackingWeight >= 0)
            {
                Console.WriteLine($"Original Weight: {weight}");
                weight += extraPackingWeight;
                Console.WriteLine($"New Weight after adding extra packing: {weight}");
                updateOldWeight = "Weight updated successfully.";
            }
            else
            {
                updateOldWeight = "Invalid extra packing weight. Weight not updated.";
            }
            return weight;
        }
        //----------------- new عشان بس متوهش ---------------------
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
            Shipment copy =(Shipment)this.MemberwiseClone();
            copy.Destination = new DeliveryAddress(this.Destination.City,
                this.Destination.Street, this.Destination.BuildingNumber);
                
            return copy;


        }
        //Static Method
        public static int GetTotalShipmentsCreated()
        {
            return totalShipmentsCreated;
        }


        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}
