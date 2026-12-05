using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    public class DeliveryCenter
    {
        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                    return null;
                return _shipments[index];
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }


        public Shipment? this[string trackingCode]
        {
            get
            {
                foreach (Shipment? shipmentIndexer in _shipments)
                {
                    if (shipmentIndexer != null && shipmentIndexer.TrackingCode == trackingCode)
                        return shipmentIndexer;
                }
                return null;
            }
        }
       //indexer
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        #region Assignment-oop02
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i]!.TrackingCode == trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;
        }
        private Shipment?[] _shipments = new Shipment?[20];
        
        private string _centerName = "Unknown";
        public string CenterName 
        {
            get => _centerName;
            set
            {
                _centerName= value;
            }
        }

         public void PrintAllShipments()
        {
            foreach (Shipment? shipment in _shipments)
            {
                if (shipment != null)
                    shipment.PrintShipment();
            }
        }
        #endregion
    }
}

