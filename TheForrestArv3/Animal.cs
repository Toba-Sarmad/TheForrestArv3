using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheForrestArv3
{
    internal class Animal // Basklass
    {
        public int Weight { get; set; }
        public bool Nocturnal { get; set; }

        public Animal(int weight, bool nocturnal)
        {
            Weight = weight;
            Nocturnal = nocturnal;
        }

        public virtual void Move(bool day)
        {
            // Inget händer
        }
    }


    class Owl : Animal // Subklass
    {
        public int WingSpan { get; set; }

        public Owl(int weight, bool nocturnal, int wingspan) : base(weight, nocturnal) 
        {
            WingSpan = wingspan;
        }

        public override void Move(bool day)
        {
            if(Nocturnal == true && day == false)
            {
                Console.WriteLine("Ugglan flyger bland träden!");
            }
            else
            {
                Console.WriteLine("Ugglan sover i trädet");
            }
        }
    }

    class Horse : Animal /// Subklass
    {
        public int HayPerDay { get; set; }

        public Horse(int weight, bool nocturnal, int hayPerDay) : base(weight, nocturnal) 
        {
            HayPerDay = hayPerDay;
        }

        public override void Move(bool day)
        {
            if (Nocturnal == false && day == true)
            {
                Console.WriteLine("Hästen galopperar.");
            }
            else
            {
                Console.WriteLine("Hästen sover under ett träd");
            }
        }
    }

    class Dolphin : Animal
    {
        public int DistancePerDay { get; set; }

        public Dolphin(int weight, bool nocturnal, int distancePerDay) : base(weight, nocturnal) 
        {
            DistancePerDay = distancePerDay;
        }

        public override void Move(bool day)
        {
            if (Nocturnal == false && day == true)
            {
                Console.WriteLine("Delfinen simmar.");
            }
            else
            {
                Console.WriteLine("Delfinen sover i djupet");
            }
        }
    }


}
