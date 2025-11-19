using System;

namespace Cardano.Core.Utils
{
    /// <summary>
    /// Runtime type checking utility, tương tự typeguard trong Python.
    /// Có thể tắt bằng biến môi trường Cardano_NO_TYPE_CHECK.
    /// </summary>
    public static class TypeCheck
    {
        private static readonly bool TypeCheckEnabled = !IsTypeCheckDisabled();

        private static bool IsTypeCheckDisabled()
        {
            var env = Environment.GetEnvironmentVariable("Cardano_NO_TYPE_CHECK");
            return env != null && (env.ToLower() == "true" || env == "1");
        }

        /// <summary>
        /// Kiểm tra kiểu runtime
        /// </summary>
        public static void CheckType<T>(object value)
        {
            if (!TypeCheckEnabled) return;

            if (value is not T)
                throw new ArgumentException($"Expected type {typeof(T).Name}, but got {value.GetType().Name}");
        }

        /// <summary>
        /// Wrapper cho Func<T>, tương tự decorator @typechecked
        /// </summary>
        public static T TypeChecked<T>(Func<T> func)
        {
            if (!TypeCheckEnabled) return func();

            var result = func();
            if (result is not T)
                throw new InvalidOperationException($"Function returned wrong type: expected {typeof(T).Name}");
            return result;
        }

        /// <summary>
        /// Wrapper cho Action không trả về giá trị
        /// </summary>
        public static void TypeChecked(Action action)
        {
            if (!TypeCheckEnabled)
            {
                action();
                return;
            }

            action();
        }
    }
}
