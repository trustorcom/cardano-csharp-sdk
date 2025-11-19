using System;

namespace Cardano.Core
{
    public class InvalidOperationException : CardanoException
    {
        public InvalidOperationException() : base() { }
        public InvalidOperationException(string message) : base(message) { }
        public InvalidOperationException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}