using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    public class Shipment
    {
        private string _trackingCode = "SH-101";
        public string TrackingCode => _trackingCode;

        private string _description = "Unknown";
        public string Description
        {
            get => _description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }
        public decimal Weight
        {
            get => field;
            set
            {
                if (value > 0)
                    field = value;
            }
        }
        private decimal _deliveryFee = 50;
        public decimal DeliveryFee
        {
            get => _deliveryFee;
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }
        public DeliveryAddress Destination { get; set; }



        public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public Shipment(string trackingCode)
        {
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);

            if (!string.IsNullOrWhiteSpace(trackingCode))
                _trackingCode = trackingCode;
        }
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
                _trackingCode = trackingCode;

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }
        public Shipment()
        {
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }
        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {_trackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
     
        //assignment 03
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }
    }


    #region Assignment-oop02
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode , string description , decimal weight, decimal deliveryFee, DeliveryAddress destination)
            :base(trackingCode , description, weight, deliveryFee, destination) { }
        public override void PrintShipment()
        {
            base.PrintShipment();
        }
    }
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee = 0;
        public decimal ExtraFee 
        {
            get => _extraFee;
            set 
            { 
                if(value>=0)
                    _extraFee = value;
            }
         }
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination , decimal extraFee)
            :base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
        }
    }
    public class InternationalShipment : Shipment
    {
        private string _destinationCountry = "Unknown";
        public string? DestinationCountry 
        { 
            get=> _destinationCountry; 
            set
            {
                if(!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            } 
        }
        private decimal _customsFee = 0;
        public decimal CustomsFee 
        { 
            get=> _customsFee;
            set
            {
                if(value>=0)
                    _customsFee = value;
            }
        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;
        public InternationalShipment(string TrackingCode,string Description , decimal Weight , decimal DeliveryFee ,DeliveryAddress Destination ,string destinationCountry, decimal customsFee)
            :base( TrackingCode,  Description,  Weight,  DeliveryFee,  Destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for {TrackingCode} - Country: {DestinationCountry}, Customs Fee: {CustomsFee} EGP");
        }
    }
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination) { }
    }
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee) { }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"PRIORITY Customs Report for {TrackingCode} - Country: {DestinationCountry}, Customs Fee: {CustomsFee} EGP");
        }
    }
}

#endregion
