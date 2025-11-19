using System;

namespace Cardano.Core
{
    public class CardanoException : Exception
    {
        public CardanoException() : base() { }
        public CardanoException(string message) : base(message) { }
        public CardanoException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}