using System.Collections.Generic;

namespace ControleGastos.Application.Common
{
    // Lightweight Result<T> that matches unit tests expectations.
    public class Result<T>
    {
        public bool IsSuccess { get; private set; }
        public T? Value { get; private set; }
        // Keep a single Error for convenience (first error) and expose all errors via Errors
        public string? Error => Errors?.Count > 0 ? Errors[0] : null;
        public IReadOnlyList<string> Errors { get; private set; } = new List<string>();

        public static Result<T> Success(T value)
        {
            return new Result<T> { IsSuccess = true, Value = value, Errors = Array.Empty<string>() };
        }

        public static Result<T> Failure(params string[] errors)
        {
            var list = (errors == null || errors.Length == 0) ? new[] { string.Empty } : errors.ToArray();
            return new Result<T> { IsSuccess = false, Errors = Array.AsReadOnly(list) };
        }

        // Backwards-compatible alias used in some services/tests
        public static Result<T> Fail(params string[] errors) => Failure(errors);
    }
}
