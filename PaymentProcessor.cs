using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyPattern_In_Action
{
    public class PaymentProcessor
    {
        public double OrderAmount;
        public bool isDeliveryFeesRequired;

        public PaymentProcessor(double orderAmount, bool isDeliveryFeesRequired = false)
        {
            OrderAmount = orderAmount;
            this.isDeliveryFeesRequired = isDeliveryFeesRequired;
        }

        public void ProcessPayment(string PaymentMethod)
        {
            if (PaymentMethod.Equals("CreditCard", StringComparison.OrdinalIgnoreCase))
            {
                CreditCard creditCard = new CreditCard
                {
                    CardNumber = "1234-5678-9876-5432",
                    ExpiryDate = "12/25",
                    Cvv = 123,
                    CardHolderName = "John Doe",
                    Balance = 1000.00 // Example balance
                };
                // Check if the credit card details are valid
                if (creditCard.Balance < OrderAmount)
                {
                    Console.WriteLine("Insufficient balance to process the payment.");
                    return;
                }
                creditCard.Balance -= GetTotalAmount();
                Console.WriteLine($"Payment of {OrderAmount} processed successfully By CardNumber {creditCard.CardNumber}. Remaining balance: {creditCard.Balance}");
            }
            else if (PaymentMethod.Equals("PayPal", StringComparison.OrdinalIgnoreCase))
            {
                string email = "mahmoud";
                string password = "1234";

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    Console.WriteLine("Invalid PayPal credentials.");
                    return;
                }
                double paypalBalance = 1000.00; // Example PayPal balance
                // Simulate PayPal payment processing
                double totalAmount = GetTotalAmount();
                if (paypalBalance < totalAmount)
                {
                    Console.WriteLine("Insufficient PayPal balance to process the payment.");
                    return;
                }
                paypalBalance -= totalAmount;
                Console.WriteLine($"Payment of {totalAmount} processed successfully via PayPal and The Reamaning is {paypalBalance}.");
            }
            else
            {
                Console.WriteLine("Invalid payment method. Please choose either CreditCard or PayPal.");
            }

        }

        private double GetTotalAmount()
        {
            return isDeliveryFeesRequired ? OrderAmount + 15 : OrderAmount;
        }
    }
}
