using System;

namespace Cardano.Core
{
    public class InvalidKeyTypeException : CardanoException
    {
        public InvalidKeyTypeException() : base() { }
        public InvalidKeyTypeException(string message) : base(message) { }
        public InvalidKeyTypeException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}