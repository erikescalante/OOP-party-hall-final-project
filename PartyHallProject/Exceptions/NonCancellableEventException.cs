using System;

namespace partyHall.Exceptions;

sealed public class NonCancellableEventException : Exception
{
    //constructors
    public NonCancellableEventException(){}
    public NonCancellableEventException(string message) : base(message){}
    public NonCancellableEventException(string message, Exception innit) : base(message, innit){}
}