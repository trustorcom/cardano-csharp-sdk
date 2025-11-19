using System;

namespace Cardano.Core
{
    public class MaxInputCountExceededException : UTxOSelectionException
    {
        public MaxInputCountExceededException() : base() { }
        public MaxInputCountExceededException(string message) : base(message) { }
        public MaxInputCountExceededException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}