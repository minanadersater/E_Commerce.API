using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Common
{
    public record Error(string code,string Description,ErrorType Type =ErrorType.Failure)
    {
        public static Error Failuer(string code = "General.Failuer", string Description = "General Failuer Desc ")
            => new Error(code, Description, ErrorType.Failure);
        public static Error Validation(string code = "General.Validation", string Description = "General Validation Desc ") 
            => new Error(code, Description, ErrorType.Validation);
        public static Error NotFound(string code = "General.NotFound", string Description = "General NotFound Desc ") 
            => new Error(code, Description, ErrorType.NotFound);
        public static Error Conflict(string code = "General.Conflict", string Description = "General Conflict Desc ") 
            => new Error(code, Description, ErrorType.Conflict);
        public static Error unauthorized(string code = "General.unauthorized", string Description = "General unauthorized Desc ")
            => new Error(code, Description, ErrorType.unauthorized);
        public static Error Forbidden(string code = "General.Forbidden", string Description = "General Forbidden Desc ")
            => new Error(code, Description, ErrorType.Forbidden);
        public static Error InvlidCredentail(string code = "General.InvlidCredentail", string Description = "General InvlidCredentail Desc ") 
            => new Error(code, Description, ErrorType.InvlidCredentail);
    }
}
