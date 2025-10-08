using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GJBM.Strings
{
    public class StringManipulator
    {
        public string ReverseString(string input)
        {
            if (input == null) return null;
            var chars = input.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }

        public string RemoveSpaces(string input)
        {
            if (input == null) return null;
            return new string(input.Where(c => !char.IsWhiteSpace(c)).ToArray());
        }
    }
}
