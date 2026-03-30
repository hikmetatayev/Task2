namespace MultiWriterTask
{
    internal class App
    {
        static bool cancelStreamA = false;
        static bool cancelStreamB = false;

        static void Main(string[] args)
        {
            Console.WriteLine("1. Open writer menu");
            Console.WriteLine("0. Close application");

            var key = Console.ReadKey().Key;

            if (key == ConsoleKey.D1)
            {
                WriterMenu();
            }
            else if (key == ConsoleKey.D0)
            {
                Environment.Exit(0);
            }
        }

        static void WriterMenu()
        {
            Console.Clear();
            Console.WriteLine("Stream A (press '1' to start)");
            Console.WriteLine("Stream B (press '2' to start)\n");
            Console.WriteLine("Type x-1 to stop Stream A");
            Console.WriteLine("Type x-2 to stop Stream B");
            Console.WriteLine("Type stopall to stop both");
            Console.WriteLine("Type exit to quit\n");

            while (true)
            {
                string command = Console.ReadLine().ToLower();

                if (command == "1")
                {
                    cancelStreamA = false;
                    Thread t1 = new Thread(WriteStreamA);
                    t1.Start();
                }
                else if (command == "2")
                {
                    cancelStreamB = false;
                    Thread t2 = new Thread(WriteStreamB);
                    t2.Start();
                }
                else if (command == "x-1")
                {
                    cancelStreamA = true;
                }
                else if (command == "x-2")
                {
                    cancelStreamB = true;
                }
                else if (command == "stopall")
                {
                    cancelStreamA = true;
                    cancelStreamB = true;
                }
                else if (command == "exit")
                {
                    Environment.Exit(0);
                }
            }
        }

        static void WriteStreamA()
        {
            Console.WriteLine("Stream A writing started");

            for (int i = 0; i < 20; i++)
            {
                if (cancelStreamA)
                {
                    Console.WriteLine("Stream A stopped");
                    return;
                }

                Thread.Sleep(200);
                File.AppendAllText("DataA.txt", i.ToString() + "\n");
            }

            Console.WriteLine("Stream A completed");
        }

        static void WriteStreamB()
        {
            Console.WriteLine("Stream B writing started");

            for (int i = 0; i < 20; i++)
            {
                if (cancelStreamB)
                {
                    Console.WriteLine("Stream B stopped");
                    return;
                }

                Thread.Sleep(200);
                File.AppendAllText("DataB.txt", i.ToString() + "\n");
            }

            Console.WriteLine("Stream B completed");
        }
    }
}