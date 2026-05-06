using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BaleService
{
    public class TextUtility
    {
        public static bool ValidateMobileNumber(string mobileNumber)
        {
            string pattern = @"^(?:\+?\d{1,3}[-. ]?)?\(?\d{3}\)?[-. ]?\d{3}[-. ]?\d{4}$";
            Match match = Regex.Match(mobileNumber, pattern);
            return match.Success;
        }
    }
}
