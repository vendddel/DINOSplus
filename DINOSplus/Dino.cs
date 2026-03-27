using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DINOSplus
{
    public class Dino
    {
        public string name { get; set; }
        public string color { get; set; }
        public double weight { get; set; }
        public int age { get; set; }
        public string type { get; set; }
        public bool adopted { get; set; }


        public Dino(string name, string color, double weight, int age, string type, bool adopted)
        {
            this.name = name;
            this.color = color;
            this.weight = weight;
            this.age = age;
            this.type = type;
            this.adopted = adopted;
        }

        public Dino(string[] data)
        {
            name = data[0];
            color = data[1];
            weight = double.Parse(data[2].Replace('.', ','));
            age = int.Parse(data[3]);
            type = data[4];
            adopted = bool.Parse(data[5]);
        }

        public override string ToString()
        {
            return $"Name: {name}, Color: {color}, Weight: {weight}, Age: {age}, Type: {type}, Adobted: {adopted}";
        }

        public bool Adopting()
        {
            if (adopted)
            {
                Console.WriteLine($"{name} már adoptálva van!!");
                return true;
            }
            else
            {
                Console.WriteLine($"{name} adoptálva lett!!");
                return false;
            }
        }

        public double Eating(double plusweight)
        {
            return weight += plusweight;
        }

        public int AgeUp(int plusAge)
        {
            return age += plusAge;
        }

        public void ReName(string newName)
        {
            if (adopted == true)
            {
                Console.WriteLine($"{name} új neve: {newName}");
                name = newName;
            }
            else
            {
                Console.WriteLine($"{name} nem adoptálva, így nem lehet átnevezni!!");
            }
        }

    }
}
