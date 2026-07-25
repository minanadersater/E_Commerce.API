using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Contracts
{
    public interface ITokenServices
    {
        string CreateToken(String userId,String email,String userName , IEnumerable<String> roles);
        

    }
}
