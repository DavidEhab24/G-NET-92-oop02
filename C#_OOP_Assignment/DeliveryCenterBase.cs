namespace C__OOP_Assignment
{
    public class DeliveryCenterBase
    {
        private string _centerName = null!;

        public Shipment? this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                for (int i = 0; i < _count; i++)
                {
                    if (string.Equals(_shipments[i].TrackingCode, trackingCode.Trim(), StringComparison.OrdinalIgnoreCase))
                        return _shipments[i];
                }

                return null;
            }
        }

        public Shipment? this[int index]
    {
        get
        {
            if (index < 0 || index >= _count)
                return null;
            return _shipments[index];
        }
        set
        {
            if (index < 0 || index >= _count)
                throw new IndexOutOfRangeException("Shipment index is out of range.");
            if (value == null)
                throw new ArgumentNullException(nameof(value), "Shipment cannot be null.");
            _shipments[index] = value;
        }
    }
    
        public bool AddShipment(Shipment shipment)
    {
        if (shipment == null)
            return false;

        if (_count >= MaxCapacity)
            return false;

        _shipments[_count] = shipment;
        _count++;
        return true;
    }
    }
}