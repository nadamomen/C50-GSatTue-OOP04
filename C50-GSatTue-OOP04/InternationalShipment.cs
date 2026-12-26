using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP04
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        string destinationCountry;
        decimal customsFee;
        public string DestinationCountry
        {
            get
            {
                return destinationCountry;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value)) destinationCountry = value;
            }
        }
        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }
            set
            {
                if (value >= 0) customsFee = value;
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return (DeliveryFee + customsFee) + (Weight * 5);
            }
            set
            {
                
            }
        }


        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry1, decimal customFee1) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry1;
            CustomsFee = customFee1;
        }
        public override void PrintShipment()
        {
            Console.WriteLine($" TrackingCode: {TrackingCode}\n Description : {Description} \n Weight: {Weight} \n DeliveryFee: {DeliveryFee} \n EstimatedCost: {EstimatedCost} \n Destination Country: {destinationCountry} \n customsFee: {customsFee}\n");
        }
        public virtual string GenerateCustomsReport()
        {
            return "customer reprot";
        }

        public string GetTrackingStatus()
        {
            return $"Shipmen {TrackingCode} is out for delivery";
        }

        public decimal CalculateInsurance()
        {
            return .12m * EstimatedCost;
        }
    }
}
