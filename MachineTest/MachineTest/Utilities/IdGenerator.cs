using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineTest.Utilities
{
    public static class IdGenerator
    {
        public static int GenerateAccountNumber()
        {
            Random random = new Random();
            return random.Next(100000000, 1000000000);
        }

        public static int GenerateAtmPin()
        {
            Random random = new Random();
            return random.Next(1000, 10000);
        }
    }
}
