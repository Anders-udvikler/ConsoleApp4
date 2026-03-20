using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public class FlightService : FlightSystem
    {
        public List<Booking> getallBookings()
        {
            return new List<Booking>
        {
            new Booking
            {
                pnr = "ABC123",
                status = BookingStatus.Ticketed,
                Passengers = new List<Passenger>
                {
                    new Passenger
                    {
                        Type = PassangerType.Adult,
                        name = "John Doe",
                        dob = new DateTime(1985, 5, 12),
                        loyaltyNumber = "LOY12345"
                    },
                    new Passenger
                    {
                        Type = PassangerType.Child,
                        name = "Jane Doe",
                        dob = new DateTime(2010, 7, 3),
                        loyaltyNumber = null
                    }
                }
            },
            new Booking
            {
                pnr = "XYZ789",
                status = BookingStatus.On_Hold,
                Passengers = new List<Passenger>
                {
                    new Passenger
                    {
                        Type = PassangerType.Adult,
                        name = "Alice Smith",
                        dob = new DateTime(1990, 3, 22),
                        loyaltyNumber = "LOY67890"
                    }
                }
            }
        };
        }

        public List<Ticket> getallTickets()
        {
            return new List<Ticket>
        {
            new Ticket
            {
                ticketNumber = "0161234567891",
                status = TicketStatus.Issued,
                issuedAt = new DateTime(2026, 3, 15, 14, 30, 0)
            },
            new Ticket
            {
                ticketNumber = "0161234567891",
                status = TicketStatus.Issued,
                issuedAt = new DateTime(2026, 3, 15, 14, 30, 0)
            }
        };
        }

        public List<Flight> SearchFlights()
        {
            return new List<Flight>
        {
            new Flight
            {
                Carrier = "SAS",
                FlightNumber = "SK923",
                DepartDateTime = new DateTime(2026, 4, 1, 10, 0, 0),
                ArriveDateTime = new DateTime(2026, 4, 1, 13, 0, 0),
                Origin = "CPH",
                Destination = "JFK",
                Price = new Money { Amount = 450, Currency = "USD" }
            },
            new Flight
            {
                Carrier = "Delta",
                FlightNumber = "DL873",
                DepartDateTime = new DateTime(2026, 4, 1, 12, 30, 0),
                ArriveDateTime = new DateTime(2026, 4, 1, 15, 20, 0),
                Origin = "CPH",
                Destination = "JFK",
                Price = new Money { Amount = 520, Currency = "USD" }
            }
        };
        }
    }
}
