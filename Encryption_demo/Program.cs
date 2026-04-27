using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
namespace Encryption_demo
{
    //stepsfor implementing encryption
    //1. import System.Security.Cryptography
    //2. Using computehash and return it
    internal class Program
    {
        static void Main(string[] args)
        {
            string Value=HashPassword("Admin@123");
            Console.WriteLine(Value);

        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha1 = SHA256.Create())
            {

                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha1.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}




