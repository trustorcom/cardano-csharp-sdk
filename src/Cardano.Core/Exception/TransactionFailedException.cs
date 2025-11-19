using System;

namespace Cardano.Core
{
    public class TransactionFailedException : CardanoException
    {
        public TransactionFailedException() : base() { }
        public TransactionFailedException(string message) : base(message) { }
        public TransactionFailedException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}