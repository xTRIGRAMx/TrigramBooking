using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrigramBooking.Share.DTOs;

namespace TrigramBooking.Console.Services
{
    public class TokenService
    {
        public string? Token { get; private set; }

        public DateTime? TokenExpiration { get; private set; }

        public void SetToken(AuthDto auth)
        {
            Token = auth.Token;
            TokenExpiration = auth.TokenExpiration;
        }

        public void ClearToken()
        {
            Token = null;
            TokenExpiration = null;
        }
    }
}
