using System;
using System.IO;

namespace SimpleFiles
{
    class Program
    {
        static void Main(string[] args)
        {
            // test array
            string[] towns = new string[] { "Bournemouth", "Poole", "Blandford", "Wimborne" };

            // create a StreamWriter object
            StreamWriter writeFile = new StreamWriter("towns.txt");

            // write contents of array to file a line at a time
            using(writeFile)
            {
                foreach(string town in towns)
                {
                    writeFile.WriteLine(town);
                }

            }

            //By using "using" we don't need to explicitly close the file

            //Now read it back in!

            // create a StreamReader object
            StreamReader readFile = new StreamReader("towns.txt");

            // read file and display on screen
            using(readFile)
            {
                string fileItem = "";
                while (fileItem != null)
                {
                    fileItem = readFile.ReadLine();
                    Console.WriteLine(fileItem);
                }
            }


            // reopen the file in "append" mode and add some more lines
            writeFile = new StreamWriter("towns.txt", true);

            using(writeFile)
            {
                writeFile.WriteLine("Cranborne");
                writeFile.WriteLine("Ringwood");
            }

            // check it's there by reading and displaying the file again
            Console.WriteLine();
            readFile = new StreamReader("towns.txt");
            using (readFile)
            {
                string fileItem = "";
                while (fileItem != null)
                {
                    fileItem = readFile.ReadLine();
                    Console.WriteLine(fileItem);
                }
            }

        }
    }
}

