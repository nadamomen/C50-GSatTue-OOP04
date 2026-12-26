using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP04
{
    internal class StandardShipment : Shipment , ITrackable ,IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }

        public override decimal EstimatedCost { 
            get
            {
                return DeliveryFee + Weight * 5;
            }
            set ; }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * .05m;
        }

        public string GetTrackingStatus()
        {
            return $"shipment {TrackingCode} is ready";
        }

        public override void PrintShipment()
        {
            Console.WriteLine($" TrackingCode: {TrackingCode}\n Description : {Description} \n Weight: {Weight} \n DeliveryFee: {DeliveryFee} \n EstimatedCost: {EstimatedCost}");

        }
    }
}
