using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Common
{
    public sealed record Error(string Code, string Message, ErrorType Type = ErrorType.Failure)
    {
        public static Error Failure(string code, string message)
            => new(code, message, ErrorType.Failure);

        public static Error Validation(string code, string message)
            => new(code, message, ErrorType.Validation);

        public static Error NotFound(string code, string message)
            => new(code, message, ErrorType.NotFound);

        public static Error Conflict(string code, string message)
            => new(code, message, ErrorType.Conflict);

        public static Error Unauthorized(string code, string message)
            => new(code, message, ErrorType.Unauthorized);

        public static Error Forbidden(string code, string message)
            => new(code, message, ErrorType.Forbidden);

        public static Error BadRequest(string code, string message)
            => new(code, message, ErrorType.BadRequest);

        public static Error Timeout(string code, string message)
            => new(code, message, ErrorType.Timeout);

        public static Error ServerError(string code, string message)
            => new(code, message, ErrorType.ServerError);
    }
}
