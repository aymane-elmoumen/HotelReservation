namespace HotelReservation.Core.Common;

public class HotelException : Exception
{
    public HotelException(string message) : base(message)
    {
    }

public HotelException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
