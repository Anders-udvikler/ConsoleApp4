using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreWCF;

namespace ConsoleApp4
{
    [ServiceContract]
    public interface FlightSystem
    {
        [OperationContract]
       
       public List<Flight> SearchFlights();

        [OperationContract]
        public List<Ticket> getallTickets();

        public List<Booking> getallBookings();


    }
}
