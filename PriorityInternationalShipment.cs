using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_session_3_Assignment;

internal class PriorityInternationalShipment:InternationalShipment
{
	public PriorityInternationalShipment(string trackingCode, string description, double weight,
                            decimal deliveryFee, decimal customsFee, string destinationCountry, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee,customsFee,destinationCountry, destination)
    {

	}

    public sealed override void GenerateCustomReport()
    {
        base.GenerateCustomReport();
    }
}
