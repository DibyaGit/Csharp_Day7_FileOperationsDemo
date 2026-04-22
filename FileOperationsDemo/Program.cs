using System;
using System.IO;

namespace FileOperationsDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            // Step 1: Define the file paths
            string filepath = "sample.txt";
            string copyPath = "copy.txt";

            try
            {
                // Step 2: Create the file
                Console.WriteLine("Creating a file...");
                File.Create(filepath).Close(); // Closing the file stream is important so other processes can use it

                // Step 3: Write Data to the file 
                Console.WriteLine("Writing to a file...");
                File.WriteAllText(filepath, "hello, this is the first line of the file ..!!");

                // Step 4: Append data to file
                Console.WriteLine("Appending data to the file ..!!");
                File.AppendAllText(filepath, "\nThis data is appended to the text");

                // Step 5: Read from the file 
                Console.WriteLine("Reading from the file:");
                string content = File.ReadAllText(filepath);

                // Print a separator and the content
                
                Console.WriteLine(content);
                
            }
            catch (Exception ex)
            {
                // If there comes an error, it will be handled by this catch block
                Console.WriteLine("An error occurred: " + ex.Message);
            }

            // Keep the console window open until the user presses a key
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}