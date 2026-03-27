using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DINOSplus
{
    internal class FileManager
    {
        public static List<Dino> ReadFile(string fileName)
        {
            List<Dino> list = new List<Dino>();
            try
            {
                foreach (string line in File.ReadAllLines(fileName, Encoding.UTF8).Skip(1))
                {
                    list.Add(new Dino(line.Split(';')));
                }
            }
            catch (Exception Error)
            {
                Console.WriteLine(Error.Message);

            }
            return list;
        }
    }
}
