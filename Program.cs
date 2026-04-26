namespace justeprix;

class Program
{
    static void Main(string[] args)
    {
        int nombreSecret = 42 ;
        int tentative;

        do
        {
            System.Console.WriteLine("devinnez le nombre secret");
             tentative = Convert.ToInt32(Console.ReadLine());
            if( tentative > nombreSecret)
            {
                Console.WriteLine("c est moins");
            }
            else if( tentative< nombreSecret)
            {
                System.Console.WriteLine("c est plus");
            }
            else
            {
                System.Console.WriteLine("bravo");
            }
            
        }while( tentative != nombreSecret);
    }
}
