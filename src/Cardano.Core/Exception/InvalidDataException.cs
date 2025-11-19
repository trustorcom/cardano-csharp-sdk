using System;

namespace Cardano.Core
{
    public class InvalidDataException : CardanoException
    {
        public InvalidDataException() : base() { }
        public InvalidDataException(string message) : base(message) { }
        public InvalidDataException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}