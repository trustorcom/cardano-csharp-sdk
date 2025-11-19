using System;

namespace Cardano.Core
{
    public class TransactionBuilderException : CardanoException
    {
        public TransactionBuilderException() : base() { }
        public TransactionBuilderException(string message) : base(message) { }
        public TransactionBuilderException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}