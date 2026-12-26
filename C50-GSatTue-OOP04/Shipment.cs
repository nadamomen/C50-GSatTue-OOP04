
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP04
{
    internal abstract class Shipment : ITrackable, IInsurable
    {
        string _TrackingCode;
        string _Description = "Unknown";
        decimal _Weight = 1;
        decimal _DeliveryFee = 50;
        public DeliveryAddress Destination { get; set; }
      
        public string TrackingCode
        {

            get
            {
                return _TrackingCode;
            }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _TrackingCode = value;
                }

            }
        }
        public string Description
        {
            get
            {
                return _Description;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _Description = value;
                }

            }
        }
        public decimal Weight
        {
            get
            {
                return _Weight;
            }
            set
            {
                if (value > 0)
                {
                    _Weight = value;
                }

            }

        }
        public decimal DeliveryFee
        {
            get
            {
                return _DeliveryFee;
            }
            private set
            {
                if (value > 0)
                {
                    _DeliveryFee = value;
                }

            }
        }
       
        public Shipment(string trackingCode)
        {
            _TrackingCode = trackingCode;

            Destination = new DeliveryAddress();
        }
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            _TrackingCode = trackingCode;
            _Description = description;
            _Weight = weight;
            _DeliveryFee = deliveryFee;
            Destination = destination;
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0) _DeliveryFee = newFee;
        }
        public void UpdateWeight(decimal NewWeight)
        {
            _Weight = NewWeight;
        }
        public void UpdateWeight(decimal NewWeight, decimal ExtrePackingWight)
        {
            _Weight = NewWeight + ExtrePackingWight;
        }

        // new
        public abstract void PrintShipment();
        public abstract decimal EstimatedCost { get; set; }
        public string GetTrackingStatus()
        {
            throw new NotImplementedException();
        }

        public decimal CalculateInsurance()
        {
            throw new NotImplementedException();
        }
    }
}
