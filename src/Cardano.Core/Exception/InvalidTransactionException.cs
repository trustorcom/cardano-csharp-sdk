using System;

namespace Cardano.Core
{
    public class InvalidTransactionException : CardanoException
    {
        public InvalidTransactionException() : base() { }
        public InvalidTransactionException(string message) : base(message) { }
        public InvalidTransactionException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}