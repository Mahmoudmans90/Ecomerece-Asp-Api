using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Contructs
{
    public interface ITokenServices
    {
        string CreateToken(string UserId , string email , string userName , IEnumerable<string> Roles) ;
    }
}
