using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    [DataContract]
    public class Flight
    {
        [DataMember(Order = 1)]
        public string Carrier { get; set; }

        [DataMember(Order = 2)]
        public string FlightNumber { get; set; }

        [DataMember(Order = 3)]
        public DateTime DepartDateTime { get; set; }

        [DataMember(Order = 4)]
        public DateTime ArriveDateTime { get; set; }

        [DataMember(Order = 5)]
        public string Origin { get; set; } // IATA code, e.g., "JFK"

        [DataMember(Order = 6)]
        public string Destination { get; set; } // IATA code

        [DataMember(Order = 7)]
        public Money Price
        {
            get; set;
        }
    }

    public enum CabinClass
    {
        Economy,
        Business,
        First
    }

    public class Money
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; }
    }

    public class PassengerCount
    {
        public int Adults { get; set; }
        public int Children { get; set; }
        public int Infants { get; set; }
    }

    [DataContract]
    public class Ticket
    {
        [DataMember(Order = 1)]
        public string ticketNumber { get; set; }
        [DataMember(Order = 2)]
        public TicketStatus status { get; set; }
        [DataMember(Order = 3)]
        public DateTime issuedAt { get; set; }
    }

    public enum paymentmethod
    {
        Card,Wallet, BankTransfer
    }

    public class Booking
    {
        [DataMember(Order = 1)]
        public string pnr { get; set; }

        [DataMember(Order = 2)]
        public BookingStatus status { get; set; }

        [DataMember(Order = 3)]
        public List<Passenger> Passengers { get; set; }
    }

    public class Passenger
    {
        [DataMember(Order = 1)]
        public PassangerType Type { get; set; }

        [DataMember(Order = 2)]
        public string name { get; set; }

        [DataMember(Order = 3)]
        public DateTime dob { get; set; }

        [DataMember(Order = 4 , IsRequired = false, EmitDefaultValue = false) ]
        public string loyaltyNumber { get; set; }
    }

    public class PaymentInfo
    {
        public paymentmethod method { get; set; }

        public int MyProperty { get; set; }

        public decimal amount { get; set; }

        public string CurrencyCode { get; set; }
    }

    public enum BookingStatus
    {
        On_Hold,
        Ticketed,
        Cancelled
    }

    public enum TicketStatus
    {
         Issued,
        Voided,
        Refunded
    }

    public enum PassangerType
    {
        Adult,
        Child,
        Infant
    }


}
