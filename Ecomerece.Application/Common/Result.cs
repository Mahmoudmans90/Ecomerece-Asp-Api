using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Common
{
    public class Result
    {
        public bool IsSucced { get; }
        public IReadOnlyList<Error> Errors { get; }
        protected Result(bool isSucced , IReadOnlyList<Error> errors)
        {
            IsSucced = isSucced;
            Errors = errors;
        }

        public static Result Ok() => new Result(true,Array.Empty<Error>());
        public static Result Fail(Error error) => new Result(false, new[] { error });
        public static Result Fail(IReadOnlyList<Error> errors) => new Result(false, errors);

    }
    public class Result<TValue> : Result
    {
        public TValue value;

        private Result(TValue value ) : base (true , Array.Empty<Error>())
        {
            this.value = value;
        }
        private Result(Error error) : base(false, new [] {error})
        {
            this.value = default!;
        }
        private Result(IReadOnlyList<Error> errors) : base(false,errors)
        {
            this.value = default!;
        }

        public static Result<TValue> Ok(TValue Value) => new Result<TValue>(Value);

        public static new Result<TValue> Fail(Error error) => new Result<TValue>(error);
        public static new Result<TValue> Fail(IReadOnlyList<Error> errors) => new Result<TValue>(errors);
        public static implicit operator Result<TValue>(TValue Value) => Ok(Value);
        public static implicit operator Result<TValue>(Error error) => Fail(error);
    }
}
