class Program
{
    static void Main(string[] args)
    {
        int[] prices = { 7, 1, 5, 3, 6, 4 };

        foreach (int price in prices)
        {
            Console.Write(Convert.ToString(price) + " ");
            
        }
        Console.WriteLine();

        Console.WriteLine(Convert.ToString(Profit(prices)));



    }

    public static int Profit(int[] prices)
    {
        int minPrice = int.MaxValue;
        int maxProfit = 0;

        foreach (int price in prices)
        {
            if (price < minPrice)
            {
                minPrice = price;
            }
            else if (price - minPrice > maxProfit)
            {
                maxProfit = price - minPrice;
            }
        }
        return maxProfit;
    }
}
