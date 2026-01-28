# 🏦 Modern ATM Simulation (.NET 9)

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white) ![.NET 9](https://img.shields.io/badge/.NET%209-512BD4?style=for-the-badge&logo=dotnet&logoColor=white) ![OOP](https://img.shields.io/badge/Architecture-SOLID-blue?style=for-the-badge)

A robust, enterprise-grade hardware simulation of an Automated Teller Machine (ATM). This project demonstrates **Advanced Object-Oriented Programming (OOP)** principles, **Clean Architecture**, and  to create a decoupled, testable, and scalable application.

Unlike basic console apps, this project simulates the interaction between software controllers, data services, and physical hardware components (Keypad, Screen, Cash Dispenser) through strict abstraction layers.

---

## 🧠 OOP Mastery & Design Principles

This project was built to demonstrate a deep understanding of software engineering fundamentals. It moves beyond procedural coding to embrace a fully modular design.

### 1. Polymorphism & The Command Pattern
Instead of using massive `switch` statements to handle logic inside the main loop, transactions are treated as polymorphic objects. The `ATM` controller doesn't need to know *how* a withdrawal works; it simply executes the `ITransaction` contract.

```csharp
// The ATM controller is agnostic to the specific transaction type
// It treats Withdrawal, Deposit, and BalanceInquiry exactly the same.
ITransaction transaction = new Withdrawal(...);
transaction.Execute();