using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP04
{
    internal class DeliveryCenter
    {
        Shipment[] shipments;
        int freepos = 0;
        const int size = 20;
        private string centerName;
        Driver _driver;

        public string CenterName
        {
            get { return centerName; }
            set { centerName = value; }
        }
        public Driver driver
        {
            get
            {
                return _driver;
            }
            set
            {
                _driver = value;
            }

        }
        public DeliveryCenter()
        {
            shipments = new Shipment[size];
        }
        public bool AddShipment(Shipment newshipment)
        {
            if (freepos == size) return false;
            shipments[freepos] = newshipment;
            freepos++;
            return true;

        }
        public bool searchbytrackingcode(string TrackingCode)
        {
            for (int i = 0; i < size; i++)
            {
                if (shipments[i].TrackingCode == TrackingCode) return true;
            }
            return false;
        }

        public bool RemoveShipment(string TrackingCode)
        {
            for (int i = 0; i < size; i++)
            {
                if (string.Equals(shipments[i].TrackingCode, TrackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            for (int i = 0; i < size; i++)
            {
                if (shipments[i] is null) continue;
                shipments[i].PrintShipment();
                Console.WriteLine();
            }
        }
        public string getthetrackcode(int i)
        {
            return shipments[i].TrackingCode;
        }
        public void print(int i)
        {
            shipments[i].PrintShipment();
        }

        public Shipment this[int idx]
        {
            get
            {
                if (idx < freepos && !(shipments[idx] is null))
                    return shipments[idx];
                else return default;
            }
            set
            {
                if (idx < size)
                    shipments[idx] = value;
            }
        }
        public Shipment this[string trackingcode]
        {
            get
            {
                for (int i = 0; i < size; i++)
                {
                    if (shipments[i] is null) continue;
                    if (shipments[i].TrackingCode == trackingcode) return shipments[i];
                }
                return default;
            }
        }
        public void PrintTrackingStatuses()
        {
            foreach (ITrackable t in shipments)
            {
                if (t is null) continue;
                Console.WriteLine(t.GetTrackingStatus());
            }
        }
        public void PrintInsurance()
        {
            foreach (IInsurable t in shipments)
            {
                if (t is null) continue;
                Console.WriteLine(t.CalculateInsurance());
            }
        }



    }
}
