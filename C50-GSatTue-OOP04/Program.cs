namespace C50_GSatTue_OOP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StandardShipment standardShipment = new StandardShipment("H1", "phone", 4, 4, new DeliveryAddress("d", "f", 4));
            ExpressShipment expressShipment  = new ExpressShipment("H2", "phone", 4, 4, new DeliveryAddress("d", "f", 4),4);
            InternationalShipment internationalShipment   = new InternationalShipment("H3", "phone", 4, 4, new DeliveryAddress("d", "f", 4),"cairo",4);
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);
            deliveryCenter.PrintAllShipments();
            deliveryCenter.PrintTrackingStatuses();
            deliveryCenter.PrintInsurance();

            ITrackable[] trackables = new Shipment[3];
            trackables[0] = standardShipment;
            trackables[1] = expressShipment;
            trackables[2] = internationalShipment;
            
            foreach (ITrackable trackable in trackables)
            {
                PrintShipment(trackable);
            }
            IInsurable[] insurables = new Shipment[3];
            insurables[0] = standardShipment;
            insurables[1] = expressShipment;
            insurables[2] = internationalShipment;
            foreach (IInsurable insurable in insurables)
            {
                PrintInsurance(insurable);
            }
           
        }
        public static void PrintShipment(ITrackable shipment)
        {
            if (shipment is null) return;
            Console.WriteLine(shipment.GetTrackingStatus());
        }
        public static void PrintInsurance(IInsurable shipment)
        {
            if (shipment is null) return;
            Console.WriteLine(shipment.CalculateInsurance());
        }
    }
}
