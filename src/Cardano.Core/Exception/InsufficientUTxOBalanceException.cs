using System;

namespace Cardano.Core
{
    public class InsufficientUTxOBalanceException : UTxOSelectionException
    {
        public InsufficientUTxOBalanceException() : base() { }
        public InsufficientUTxOBalanceException(string message) : base(message) { }
        public InsufficientUTxOBalanceException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}