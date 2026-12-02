using System;
using System.Net;

namespace ImdbApi.Exceptions
{
    public class FieldValueNullException : AppException
    {
        public FieldValueNullException() : base(string.Empty, HttpStatusCode.BadRequest) { }
        public FieldValueNullException(string message) : base(message, HttpStatusCode.BadRequest) { }
        public FieldValueNullException(string message, Exception innerException)
            : base(message, HttpStatusCode.BadRequest, innerException) { }
    }
}
