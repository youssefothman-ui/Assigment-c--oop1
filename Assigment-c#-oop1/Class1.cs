using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_c__oop1
{
    

    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return BuildingNumber + " " + Street + ", " + City;
        }

      
        //.2
        public struct Shipment
        {
            private string _trackingCode;
            private string _description;
            private double _weight;
            private decimal _deliveryFee;

            public string TrackingCode
            {
                get { return _trackingCode; }
            }

            public string Description
            {
                get { return _description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _description = value;
                }
            }

            public double Weight
            {
                get { return _weight; }
                set
                {
                    if (value > 0)
                        _weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get { return _deliveryFee; }
                private set
                {
                    if (value > 0)
                        _deliveryFee = value;
                }
            }

            public DeliveryAddress Destination { get; set; }

            public decimal EstimatedCost
            {
                get { return DeliveryFee + ((decimal)Weight * 5); }
            }

            // Answer:

            public Shipment(string trackingCode)
            {
                _trackingCode =
                    string.IsNullOrWhiteSpace(trackingCode)
                    ? "UNKNOWN"
                    : trackingCode;

                _description = "Unknown";
                _weight = 1;
                _deliveryFee = 50;

                Destination = new DeliveryAddress(
                    "Unknown", "Unknown", 0);
            }
            //3
            public Shipment(
                string trackingCode,
                string description,
                double weight,
                decimal deliveryFee,
                DeliveryAddress destination)
            {
                _trackingCode =
                    string.IsNullOrWhiteSpace(trackingCode)
                    ? "UNKNOWN"
                    : trackingCode;

                _description = "Unknown";
                _weight = 1;
                _deliveryFee = 50;

                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
            }
            // 4

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                {
                    DeliveryFee = newFee;
                }
            }

            public void PrintShipment()
            {
                Console.WriteLine("Tracking Code: " + TrackingCode);

                Console.WriteLine("Description: " + Description);

                Console.WriteLine("Weight: " + Weight + " KG");

                Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");

                Console.WriteLine("Destination: " + Destination.GetFullAddress());

                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }



            // Answer:

            public struct DeliveryCenter
            {
                private Shipment[] _shipments;
                private int _count;

                public DeliveryCenter()
                {
                    _shipments = new Shipment[10];
                    _count = 0;
                }

                // Integer Indexer

                public Shipment this[int index]
                {
                    get
                    {
                        if (index >= 0 && index < 10 &&
                            _shipments != null)
                        {
                            return _shipments[index];
                        }

                        return default;
                    }

                    set
                    {
                        if (index >= 0 && index < 10 &&
                            _shipments != null)
                        {
                            _shipments[index] = value;
                        }
                    }
                }

                // String Indexer 5

                public Shipment this[string trackingCode]
                {
                    get
                    {
                        if (_shipments == null)
                            return default;

                        for (int i = 0; i < _count; i++)
                        {
                            if (_shipments[i].TrackingCode == trackingCode)
                            {
                                return _shipments[i];
                            }
                        }

                        return default;
                    }
                }

                // AddShipment Method

                public bool AddShipment(Shipment shipment)
                {
                    if (_shipments == null || _count >= 10)
                    {
                        return false;
                    }

                    _shipments[_count] = shipment;
                    _count++;

                    return true;
                }
            }
        }

        

    }

}
