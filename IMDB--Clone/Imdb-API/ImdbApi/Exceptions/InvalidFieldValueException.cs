using System;
using System.Net;

namespace ImdbApi.Exceptions
{
    public class InvalidFieldValueException : AppException
    {
        public InvalidFieldValueException() : base(string.Empty, HttpStatusCode.BadRequest) { }
        public InvalidFieldValueException(string message) : base(message, HttpStatusCode.BadRequest) { }
        public InvalidFieldValueException(string message, Exception innerException)
            : base(message, HttpStatusCode.BadRequest, innerException) { }
    }
}
