using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_02_Assignment
{
    internal class InternationalShipment : Shipment
    {
        private string? destinationcountry;
        private decimal customsfee;



        public InternationalShipment(string? trackingCode, string? description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationcountry , decimal customsfee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationcountry;
            CustomsFee = customsfee;
        }

        public string DestinationCountry
        {
            get { return DestinationCountry; }
            set 
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    DestinationCountry = value;
                }
                else
                {
                    throw new ArgumentException("DestinationCountry cannot be null, empty, or whitespace.", nameof(value));
                }
            }
        }


        public decimal CustomsFee
        {
            get { return CustomsFee; }
            set
            {
                if (value >= 0)
                {
                    CustomsFee = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "CustomsFee must be greater than or equal to 0.");
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) +CustomsFee; }
        }


    }
}
