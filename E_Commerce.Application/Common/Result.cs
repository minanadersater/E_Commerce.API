using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Common
{
    public class Result
    {
        public bool IsSuccess { get; }
        public IReadOnlyList<Error> Errors { get; }

        protected Result(bool isSuccess, IReadOnlyList<Error> errors)
        {
            IsSuccess = isSuccess;
            Errors=errors;
        }

        public static Result Ok ()=>new Result(true,Array.Empty<Error>());
        public static Result Fail ( Error error)=>new Result(false, new[] {error});
        public static Result Fail (IReadOnlyList<Error>Errors)=>new Result(false, Errors);

    }
    public class Result<Tvalue> : Result
    {
        private readonly Tvalue _vlue;
        public Tvalue data => IsSuccess ? _vlue:default ;
        private Result(Tvalue value):base (true,Array.Empty<Error>())
        {
            _vlue = value;
            
        }
        private Result(Error error) : base(false, new[] {error})
        {
            _vlue = default!;

        }
        private Result(IReadOnlyList<Error> errors) : base(false, errors)
        {
            _vlue = default!;  

        }

        public static Result<Tvalue> ok(Tvalue value) => new Result<Tvalue>(value); 
        public new static Result<Tvalue> Fail(Error error) => new Result<Tvalue>(error); 
        public new static Result<Tvalue> Fail(IReadOnlyList<Error> errors) => new Result<Tvalue>(errors); 
        public static implicit operator Result<Tvalue> (Tvalue value) =>ok(value);
        public static implicit operator Result<Tvalue> (Error value) =>Fail(value);
    }
}
