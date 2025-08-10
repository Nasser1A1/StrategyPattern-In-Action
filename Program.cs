namespace StrategyPattern_In_Action
{
    public class Program
    {
        static void Main(string[] args)

        {
            // Order Amount
            Console.Write("Enter Order Amount: ");
            var UserInput = Console.ReadLine();
            double ammount = 0.0;
            while (string.IsNullOrEmpty(UserInput) || !double.TryParse(UserInput, out ammount) || ammount <= 0)
            {
                Console.Write("Invalid input. Please enter a valid order amount (Money Money Money) Number > 0: ");
                UserInput = Console.ReadLine();
            }
            Console.Write("Enter PaymentMethod: ");
            var paymentMethod = Console.ReadLine();
            List<string> paymentMethods = new List<string> { "CreditCard", "PayPal" };
            bool PaymentMethodfound = paymentMethods.Any(n => n.IndexOf(paymentMethod, StringComparison.OrdinalIgnoreCase) >= 0);
            while (!PaymentMethodfound)
            {
                Console.WriteLine("Invalid Payment Method. Please enter a valid payment method (CreditCard or PayPal): ");
                paymentMethod = Console.ReadLine();
                PaymentMethodfound = paymentMethods.Any(n => n.IndexOf(paymentMethod, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            
         
            
             PaymentProcessor paymentProcessor = new PaymentProcessor(ammount);
             paymentProcessor.ProcessPayment(paymentMethod);
            
      

      
        }
    }
}
