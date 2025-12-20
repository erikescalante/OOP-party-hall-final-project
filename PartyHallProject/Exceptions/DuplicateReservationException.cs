using System;

namespace partyHall.Exceptions;

sealed public class DuplicateReservationException : Exception
{
    //constructors
    public DuplicateReservationException(){}
    public DuplicateReservationException(string message) : base(message){}
    public DuplicateReservationException(string message, Exception innit) : base(message, innit){}
}