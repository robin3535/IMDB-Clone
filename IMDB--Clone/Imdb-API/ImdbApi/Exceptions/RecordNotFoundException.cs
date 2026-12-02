using System;
using System.Net;

namespace ImdbApi.Exceptions
{
    public class RecordNotFoundException : AppException
    {
        public RecordNotFoundException() : base(string.Empty, HttpStatusCode.NotFound) { }
        public RecordNotFoundException(string message) : base(message, HttpStatusCode.NotFound) { }
        public RecordNotFoundException(string message, Exception innerException)
            : base(message, HttpStatusCode.NotFound, innerException) { }
    }
}
