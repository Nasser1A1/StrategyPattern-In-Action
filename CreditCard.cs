using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyPattern_In_Action
{
    public class CreditCard
    {
        public int Cvv { get; set; }
        public required string CardNumber { get; set; }
        public required string ExpiryDate { get; set; }
        public string CardHolderName { get; set; } = string.Empty;

        public double Balance { get; set; } 


    }
}
