using System;

namespace MachineTest.Utilities
{
    public static class IdGenerator
    {
        private static Random random = new Random();

        public static int GenerateAccountNumber()
        {
            return random.Next(100000000, 999999999);
        }

        public static int GenerateAtmPin()
        {
            return random.Next(1000, 9999);
        }
    }
}
