using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_session_3_Assignment;

internal sealed class CompletedShipment:Shipment
{
	public CompletedShipment(string trackingCode):base(trackingCode)
	{

	}
}
