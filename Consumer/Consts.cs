using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consumer
{
    public class Consts
    {
        public static IEnumerable<string> goodPermiterRawValues = new List<string>
        {
            "good",
            "GOOD",
            "Good",
            "gud"
        };
        public static IEnumerable<string> BadPermiterRawValues = new List<string>
        {
            "Bad",
            "BAD",
            "bad",
            "bed"
        };
    }
}
