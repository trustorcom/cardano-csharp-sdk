using System;

namespace Cardano.Core
{
    public class InvalidAddressInputException : CardanoException
    {
        public InvalidAddressInputException() : base() { }
        public InvalidAddressInputException(string message) : base(message) { }
        public InvalidAddressInputException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}