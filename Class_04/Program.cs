namespace Class_04
{
    internal class Program
    {
        public static bool IsPrime(int number)
        {
            if (number <= 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            var boundary = (int)Math.Floor(Math.Sqrt(number));

            for (int i = 3; i <= boundary; i += 2)
                if (number % i == 0)
                    return false;

            return true;
        }
        static void Main(string[] args)
        {
            //1.
            //Task task = new Task(() =>
            //Console.WriteLine(DateTime.Now));
            //task.Start();
            //Task task2 = Task.Factory.StartNew(() =>
            //Console.WriteLine(DateTime.Now));
            //Task task3 = Task.Run(() =>
            //Console.WriteLine(DateTime.Now));
            //Console.ReadLine();

            //2-3.
            //Task task = new Task(() =>
            //{
            //    Console.WriteLine("Enter start : ");
            //    int start = int.Parse(Console.ReadLine());

            //    Console.WriteLine("Enter end : ");
            //    int end = int.Parse(Console.ReadLine());
            //    for (int i = start; i <= end; i++)
            //    {
            //       if (IsPrime(i))
            //        {
            //            Console.WriteLine(i);
            //        }
            //    }


            //});
            //task.Start();
            //task.Wait();
            //Console.ReadLine();

            

            




        }
    }
}
