namespace TheForrestArv3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("The Forrest");

            List<Animal> forrest = new List<Animal>();

            forrest.Add(new Owl(3500, true, 94));
            forrest.Add(new Horse(1200, false, 30));
            forrest.Add(new Dolphin(100000, false, 3750));
            forrest.Add(new Owl(330, true, 77));
            forrest.Add(new Horse(1360, false, 34));
            forrest.Add(new Dolphin(120000, false, 2480));
            // forrest.Add(new Animal(1234, false));

            // List<Owl> OwlsInForrest = new List<Owl>();
            // OwlsInForrest.Add(new Owl(3500, true, 94));

            bool day = true;

            while (true)
            {
                string key = Console.ReadKey().Key.ToString();

                Console.Clear();

                // Console.WriteLine(key);
                switch (key)
                {
                    case "D":
                        day = true;
                        Console.WriteLine("Nu är det dag!");
                        break;
                    case "N":
                        day = false;
                        Console.WriteLine("Nu är det natt!");
                        break;

                }







                foreach (Animal animal in forrest)
                {
                    Console.Write(animal.GetType().Name + " Vikt: " + animal.Weight + " Nocturnal: " + animal.Nocturnal);

                    if (animal is Owl)
                    {
                        Console.WriteLine(" Wingspan: " + ((Owl)animal).WingSpan);
                    }
                    if (animal is Horse)
                    {
                        Console.WriteLine(" Hay per day: " + ((Horse)animal).HayPerDay);
                    }
                    if (animal is Dolphin)
                    {
                        Dolphin dolphin = (Dolphin)animal;
                        Console.WriteLine(" Distance per day: " + dolphin.DistancePerDay);
                    }


                    animal.Move(day);



                }
            }
        }
    }
}
