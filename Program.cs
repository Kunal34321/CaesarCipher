
using System;
using System.IO;

class Program
{
    static string Encrypt(string text, int shift)
    {
        string result = "";
        shift %= 26;

        foreach (char c in text)
        {
            if (c >= 'A' && c <= 'Z')
            {
                char encrypted = (char)('A' + (c - 'A' + shift) % 26);
                result += encrypted;
            }
            else if (c >= 'a' && c <= 'z')
            {
                char encrypted = (char)('a' + (c - 'a' + shift) % 26);
                result += encrypted;
            }
            else
            {
                result += c;
            }
        }

        return result;
    }

    static string Decrypt(string text, int shift)
    {
        string result = "";
        shift %= 26;

        foreach (char c in text)
        {
            if (c >= 'A' && c <= 'Z')
            {
                char decrypted = (char)('A' + (c - 'A' - shift + 26) % 26);
                result += decrypted;
            }
            else if (c >= 'a' && c <= 'z')
            {
                char decrypted = (char)('a' + (c - 'a' - shift + 26) % 26);
                result += decrypted;
            }
            else
            {
                result += c;
            }
        }

        return result;
    }

    static void Main()
    {
        Console.Write("Enter the text filename: ");

        string? fileName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(fileName))
        {
            Console.WriteLine("Invalid filename!");
            return;
        }

        string safeFileName = Path.GetFileName(fileName);

        string filePath = Path.Combine(
            AppContext.BaseDirectory,
            safeFileName
        );

        // Individual state file for each text file
        string statePath = filePath + ".state";

        // Load previously saved encryption key
        int? savedShift = null;

        if (File.Exists(statePath))
        {
            string savedState = File.ReadAllText(statePath).Trim();

            if (int.TryParse(savedState, out int key) &&
                key >= 1 && key <= 25)
            {
                savedShift = key;
            }
        }

        bool isEncrypted = savedShift.HasValue;

        // Validate encryption key
        int shift;

        while (true)
        {
            Console.Write("Enter encryption shift key (1-25): ");

            if (int.TryParse(Console.ReadLine(), out shift) &&
                shift >= 1 && shift <= 25)
            {
                break;
            }

            Console.WriteLine("Invalid key! Enter a number between 1 and 25.");
        }

        Console.WriteLine("\nFile location: " + filePath);
        Console.WriteLine("State location: " + statePath);

        // Check if file exists
        if (!File.Exists(filePath))
        {
            Console.WriteLine("Error: " + safeFileName + " was not found!");
            return;
        }

        while (true)
        {
            Console.WriteLine("\n===== CAESAR CIPHER =====");
            Console.WriteLine("1. Encrypt File");
            Console.WriteLine("2. Decrypt File");
            Console.WriteLine("3. Exit");

            Console.Write("\nChoose an option: ");

            string? choice = Console.ReadLine();

            try
            {
                if (choice == "1")
                {
                    if (isEncrypted)
                    {
                        Console.WriteLine("File is already encrypted!");
                    }
                    else
                    {
                        Console.Write("Are you sure you want to encrypt this file? (Y/N): ");

string? confirmation = Console.ReadLine();

if (confirmation?.ToUpper() != "Y")
{
    Console.WriteLine("Encryption cancelled!");
    continue;
}
                        string text = File.ReadAllText(filePath);

                        string encrypted = Encrypt(text, shift);

                        File.WriteAllText(filePath, encrypted);

                        File.WriteAllText(statePath, shift.ToString());

                        savedShift = shift;
                        isEncrypted = true;

                        Console.WriteLine("\nEncrypted Message:");
                        Console.WriteLine(encrypted);

                        Console.WriteLine("\nFile encrypted successfully!");
                        Console.WriteLine("Encryption key saved!");
                    }
                }
                else if (choice == "2")
                {
                    if (!isEncrypted)
                    {
                        Console.WriteLine("File is not encrypted!");
                    }
                    else
                    {
                        Console.Write("Are you sure you want to decrypt this file? (Y/N): ");

string? confirmation = Console.ReadLine();

if (confirmation?.ToUpper() != "Y")
{
    Console.WriteLine("Decryption cancelled!");
    continue;
}
                        string text = File.ReadAllText(filePath);

                        Console.WriteLine("\nBefore Decryption:");
                        Console.WriteLine(text);

                        // Use the previously saved key
                        string decrypted = Decrypt(text, savedShift!.Value);

                        Console.WriteLine("\nAfter Decryption:");
                        Console.WriteLine(decrypted);

                        File.WriteAllText(filePath, decrypted);

                        string verification = File.ReadAllText(filePath);

                        if (verification == decrypted)
                        {
                            File.WriteAllText(statePath, "false");

                            savedShift = null;
                            isEncrypted = false;

                            Console.WriteLine("\nDecryption successful!");
                            Console.WriteLine("File contents verified!");
                        }
                        else
                        {
                            Console.WriteLine("\nFile verification failed!");
                        }
                    }
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid option!");
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine("File error: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Access error: " + ex.Message);
            }
        }
    }
}

