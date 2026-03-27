namespace DINOSplus
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Dino> list = FileManager.ReadFile("dino.csv");
            foreach (Dino item in list)
            {
                Console.WriteLine(item.ToString());
            }
            Console.WriteLine("------------------------------------------------------------------------------------------------------");


            Console.WriteLine($"{list.Count}db Dínónk van.");
            Console.WriteLine("------------------------------------------------------------------------------------------------------");

            Dino oldest = list[0];
            foreach (Dino item in list)
            {
                if (item.age > oldest.age)
                {
                    oldest = item;
                    oldest.AgeUp(1);
                }
            }
            Console.WriteLine($"A legidősebb dínó: {oldest.name}, {oldest.age} éves.");
            Console.WriteLine("------------------------------------------------------------------------------------------------------");



            for (int i = 0; i < list.Count; i++)
            {
                for (int j = 0; j < list.Count - 1; j++)
                {
                    if (list[j].age > list[j + 1].age)
                    {
                        Dino temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }
            Console.WriteLine("Kor szerinti rendezes:");
            foreach (Dino item in list)
            {
                Console.WriteLine(item.ToString());
            }
            Console.WriteLine("------------------------------------------------------------------------------------------------------");

            for (int i = 0; i < list.Count; i++)
            {
                for (int j = 0; j < list.Count - 1; j++)
                {
                    if (string.Compare(list[j].name, list[j + 1].name) > 0)
                    {
                        Dino temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }
            Console.WriteLine("Név szerinti rendezes:");
            foreach (Dino item in list)
            {
                Console.WriteLine(item.ToString());
            }
            Console.WriteLine("------------------------------------------------------------------------------------------------------");

            Dino heavyest = list[0];
            foreach (Dino item in list)
            {
                if (item.weight > heavyest.weight)
                {
                    heavyest = item;
                }
            }
            Console.WriteLine($"A legnehezebb dino: {heavyest.name}, {heavyest.weight} kg.");
            Console.WriteLine("------------------------------------------------------------------------------------------------------");

            List<Dino> tDinos = new List<Dino>();
            foreach (Dino item in list)
            {
                if (item.type.StartsWith("T") && !tDinos.Contains(item))
                {
                    tDinos.Add(item);
                }
            }
            Console.WriteLine("T-vel kezdődő dínók:");
            foreach (Dino item in tDinos)
            {
                Console.WriteLine(item.ToString());
            }
            Console.WriteLine("------------------------------------------------------------------------------------------------------");
            Console.WriteLine("+8 feladat ------");

            //plusz nyoolc feladat
            //1
            //használd az Adopting metódust es írd ki hogy melyik dínó van adoptálva, és melyik nincs.
            Console.WriteLine("Adoptált dínók:");
            foreach (Dino item in list)
            {
                if (item.Adopting())
                {
                    Console.WriteLine($"{item.name} adoptálva van.");
                }
                else
                {
                    Console.WriteLine($"{item.name} nincs adoptálva.");
                }
            }
            Console.WriteLine("------------------------------------------------------------------------------------------------------");
            //2
            //atlag suly.
            double sum = 0;
            foreach (Dino item in list)
            {
                sum += item.weight;
            }
            Console.WriteLine($"A dínók átlagos súlya: {sum / list.Count} kg.");
            Console.WriteLine("------------------------------------------------------------------------------------------------------");
            //3
            //atlag eletkor.
            double sumAge = 0;
            foreach (Dino item in list)
            {
                sumAge += item.age;
            }
            Console.WriteLine($"A dínók átlagos életkora: {sumAge / list.Count} év.");
            Console.WriteLine("------------------------------------------------------------------------------------------------------");
            //4
            //hasznald a rename metodust
            Console.WriteLine("Dínók átnevezése:");
            foreach (Dino item in list)
            {
                item.ReName(item.name + "_DINO");
                Console.WriteLine(item.ToString());
            }
            Console.WriteLine("------------------------------------------------------------------------------------------------------");
            //5
            //hasznald az Eating metodust
            Console.WriteLine("Dínók etetése:");
            foreach (Dino item in list)
            {
                Console.WriteLine($"{item.name} súlya etetés előtt: {item.weight} kg.");
                item.Eating(10);
                Console.WriteLine($"Etetés után: {item.weight} kg.");
            }
            Console.WriteLine("------------------------------------------------------------------------------------------------------");
            //6
            //kulonbozo dino szinek
            List<string> szinek = new List<string>();
            foreach (Dino item in list)
            {
                if (!szinek.Contains(item.color))
                {
                    szinek.Add(item.color);
                }
            }
            Console.WriteLine("Dínók színei:");
            foreach (string item in szinek)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("------------------------------------------------------------------------------------------------------");

            //7
            //adj meg egy színt es irasd ki hogy melyik dinok olyan szinuak
            Console.WriteLine("Adj meg egy színt:");
            string colorbekerdezes = Console.ReadLine();
            Console.WriteLine($"{colorbekerdezes} színű dínók:");
            foreach (Dino item in list)
            {
                if (item.color == colorbekerdezes)
                {
                    Console.WriteLine($"{item.name} - {item.color}");
                }
            }
            Console.WriteLine("------------------------------------------------------------------------------------------------------");

            //8
            //hany dino van egy tipusbol
            Console.WriteLine("Típusok:");
            List<string> tipusok = new List<string>();
            foreach (Dino item in list)
            {
                if (!tipusok.Contains(item.type))
                {
                    tipusok.Add(item.type);
                }
            }
            foreach (string item in tipusok)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Adj meg egy típust:");
            string typebekerdezes = Console.ReadLine();
            int mennyicount = 0;
            foreach (Dino item in list)
            {
                if (item.type == typebekerdezes)
                {
                    mennyicount++;
                }
            }
            Console.WriteLine($"{typebekerdezes} tipusu dinoszauroszk szama: {mennyicount}");
            Console.WriteLine("------------------------------------------------------------------------------------------------------");

        }
    }
}
