namespace Assignment05
{
    public struct DeliveryCenter
    {
        private Shipment[] shipments;

        public DeliveryCenter()
        {
            shipments = new Shipment[10];
        }

        public bool AddShipment(Shipment shipment)
        {
            if (string.IsNullOrWhiteSpace(shipment.TrackingCode))
                return false;

            if (shipments == null)
                shipments = new Shipment[10];

            for (int i = 0; i < shipments.Length; i++)
            {
                if (string.IsNullOrEmpty(shipments[i].TrackingCode))
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public Shipment GetShipment(int index)
        {
            if (shipments != null && index >= 0 && index < shipments.Length)
                return shipments[index];

            return default;
        }

        public Shipment FindShipment(string code)
        {
            if (shipments != null && !string.IsNullOrWhiteSpace(code))
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == code)
                        return shipments[i];
                }
            }
            return default;
        }
    }
}
