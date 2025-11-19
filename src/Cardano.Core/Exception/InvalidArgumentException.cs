using System;

namespace Cardano.Core
{
    public class InvalidArgumentException : CardanoException
    {
        public InvalidArgumentException() : base() { }
        public InvalidArgumentException(string message) : base(message) { }
        public InvalidArgumentException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}