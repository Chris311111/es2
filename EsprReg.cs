using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace espressioneregolare
{
    internal class EsprReg
    {
        private string input;
        private string esprReg;

        public EsprReg(string input, string esprReg)
        {
            SetInput(input);
            SetEsprReg(esprReg);
        }

        public void SetInput(string input)
        {
            this.input = input;
        }
        public void SetEsprReg(string esprReg)
        {
            this.esprReg = esprReg;
        }

        public bool TestEspr()
        {
            bool isMatch = Regex.IsMatch(input, esprReg);
            return isMatch;
        }
    }
}

