using System;

namespace Cardano.Core
{
    public class DecodingException : CardanoException
    {
        public DecodingException() : base() { }
        public DecodingException(string message) : base(message) { }
        public DecodingException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}