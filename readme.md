# 🔐 Caesar Cipher – Text File Encryptor & Decryptor

A C# console application that encrypts and decrypts text files using the **Caesar Cipher** algorithm.

The application supports custom encryption keys, multiple text files, persistent encryption-state tracking, and automatic key storage for decryption.

## ✨ Features

- **Caesar Cipher Encryption:** Encrypt text files using a shift-based substitution cipher.
- **Decryption:** Restore encrypted text files to their original contents.
- **Custom Encryption Key:** Choose a shift value between 1 and 25.
- **File Handling:** Read and write directly to `.txt` files.
- **Multiple File Support:** Encrypt and decrypt different text files independently.
- **Persistent State Tracking:** Remember whether individual files are encrypted, even after restarting the application.
- **Automatic Key Storage:** Save the encryption key for each file and retrieve it during decryption.
- **Input Validation:** Handle invalid filenames, encryption keys, and menu selections.
- **Confirmation Prompts:** Ask users before performing encryption or decryption.
- **File Verification:** Verify that decrypted contents were successfully written.

## 🛠️ Technologies Used

- C#
- .NET
- .NET Console Application
- File Handling (`System.IO`)
- Git & GitHub

## 📁 Project Structure

```text
CaesarCipher/
│
├── Program.cs
├── message.txt
├── secret.txt
├── CaesarCipher.csproj
├── README.md
└── .gitignore
```

State files are generated automatically for individual text files.

Example:

```text
message.txt
message.txt.state

secret.txt
secret.txt.state
```

## ⚙️ Installation & Setup

### Prerequisites

- Windows 10/11 or another supported .NET platform.
- .NET SDK installed.
- Git (optional, for cloning the repository).

### Clone the Repository

```bash
git clone https://github.com/Kunal34321/CaesarCipher.git
```

### Navigate to the Project

```bash
cd CaesarCipher
```

### Run the Application

```bash
dotnet run
```

## 🚀 How to Use

1. Run the application.
2. Enter the name of the text file.
3. Enter an encryption shift key between 1 and 25.
4. Select an operation from the menu.

```text
===== CAESAR CIPHER =====

1. Encrypt File
2. Decrypt File
3. Exit

Choose an option:
```

### Example: Encryption

Original text:

```text
Hello World!
Welcome to my project.
```

Shift key: `3`

Encrypted text:

```text
Khoor Zruog!
Zhofrph wr pb surmhfw.
```

### Example: Decryption

The application retrieves the previously saved encryption key and restores the original text.

```text
Hello World!
Welcome to my project.
```

## 🧠 Concepts Practiced

This project helped explore and practice:

- Variables and data types
- Methods and return values
- Strings and character manipulation
- Loops (`foreach`, `while`)
- Conditional statements (`if`, `else`)
- Type conversion and validation (`int.TryParse`)
- File handling (`File.ReadAllText`, `File.WriteAllText`, `File.Exists`)
- Exception handling (`try`, `catch`)
- Boolean state management
- Persistent data storage
- Path manipulation (`Path.Combine`, `Path.GetFileName`)
- Basic algorithm implementation

## ⚠️ Security Disclaimer

This project implements the classical Caesar Cipher for educational purposes.

The Caesar Cipher is not suitable for protecting confidential information because its small key space makes it easy to break.

Encryption keys are also stored in plaintext in the application's state files.

Do not use this application for securing sensitive or confidential data.

## 👨‍💻 Author

**Kunal**

GitHub: [@Kunal34321](https://github.com/Kunal34321)

---

⭐ If you find this project interesting, consider giving the repository a star!
