using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP04
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        decimal extraFee;

        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }
            set
            {
                if (value >= 0) extraFee = value;
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return (DeliveryFee + extraFee) + (Weight * 5);
            }
            set { }
        }


        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine($" TrackingCode: {TrackingCode}\n Description : {Description} \n Weight: {Weight} \n DeliveryFee: {DeliveryFee} \n EstimatedCost: {EstimatedCost} \n extraFee : {extraFee}");
        }

        public string GetTrackingStatus()
        {
            return $"shipment {TrackingCode} has been delivered";
        }

        public decimal CalculateInsurance()
        {
            return .08m * EstimatedCost;
        }
    }
}
