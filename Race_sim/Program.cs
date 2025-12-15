using Controller;

namespace Race_sim
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.CursorVisible = false;
            Console.SetWindowSize(Console.LargestWindowWidth, Console.LargestWindowHeight);

            Data.Initialize();
            Visualize.Initialize();

            for (; ; )
            {
                Thread.Sleep(100);
            }
        }
    }
}