using System;
using System.Collections.Generic;
using System.Linq;

namespace DictionaryProject
{
    class Program
    {
        static Dictionary<string, List<string>> students = new Dictionary<string, List<string>>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("==================================");
                Console.WriteLine(" Dictionary Project");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Populate Dictionary");
                Console.WriteLine("2. Display Dictionary");
                Console.WriteLine("3. Remove a Key");
                Console.WriteLine("4. Add a New Key and Value");
                Console.WriteLine("5. Add a Value to an Existing Key");
                Console.WriteLine("6. Sort the Keys");
                Console.WriteLine("7. Exit");
                Console.Write("\nChoose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PopulateDictionary();
                        break;

                    case "2":
                        DisplayDictionary();
                        break;

                    case "3":
                        RemoveKey();
                        break;

                    case "4":
                        AddNewKeyValue();
                        break;

                    case "5":
                        AddValueToExistingKey();
                        break;

                    case "6":
                        SortKeys();
                        break;

                    case "7":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }
        }

        // Populates the dictionary with sample data.
        static void PopulateDictionary()
        {
            students.Clear();

            students.Add("Julie", new List<string> { "C#" });
            students.Add("Alex", new List<string> { "Python" });
            students.Add("Taylor", new List<string> { "Java" });
            students.Add("Jordan", new List<string> { "C++" });
            students.Add("Morgan", new List<string> { "JavaScript" });

            Console.WriteLine("\nDictionary populated successfully.");
            Pause();
        }

        // Displays the dictionary using foreach enumeration.
        static void DisplayDictionary()
        {
            Console.WriteLine();

            if (students.Count == 0)
            {
                Console.WriteLine("Dictionary is empty.");
            }
            else
            {
                foreach (KeyValuePair<string, List<string>> entry in students)
                {
                    Console.Write(entry.Key + " -> ");

                    foreach (string language in entry.Value)
                    {
                        Console.Write(language + " ");
                    }

                    Console.WriteLine();
                }
            }

            Pause();
        }

        // Removes a key chosen by the user.
        static void RemoveKey()
        {
            Console.Write("\nEnter the student's name to remove: ");
            string key = Console.ReadLine();

            if (students.Remove(key))
            {
                Console.WriteLine("Key removed successfully.");
            }
            else
            {
                Console.WriteLine("Key not found.");
            }

            Pause();
        }

        // Adds a completely new key/value pair.
        static void AddNewKeyValue()
        {
            Console.Write("\nEnter student name: ");
            string key = Console.ReadLine();

            if (students.ContainsKey(key))
            {
                Console.WriteLine("That key already exists.");
            }
            else
            {
                Console.Write("Enter favorite programming language: ");
                string value = Console.ReadLine();

                students.Add(key, new List<string> { value });

                Console.WriteLine("New key/value added.");
            }

            Pause();
        }

        // Adds another value to an existing key.
        static void AddValueToExistingKey()
        {
            Console.Write("\nEnter existing student name: ");
            string key = Console.ReadLine();

            if (students.ContainsKey(key))
            {
                Console.Write("Enter another programming language: ");
                string value = Console.ReadLine();

                students[key].Add(value);

                Console.WriteLine("Value added successfully.");
            }
            else
            {
                Console.WriteLine("Key not found.");
            }

            Pause();
        }

        // Sorts and displays the keys alphabetically.
        static void SortKeys()
        {
            Console.WriteLine("\nKeys in alphabetical order:\n");

            List<string> keys = students.Keys.ToList();
            keys.Sort();

            foreach (string key in keys)
            {
                Console.Write(key + " -> ");

                foreach (string value in students[key])
                {
                    Console.Write(value + " ");
                }

                Console.WriteLine();
            }

            Pause();
        }

        // Keeps the console window open.
        static void Pause()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }
}