# SOLID-LSP-Liskov-Substitution-Principle

This repository demonstrates the **Liskov Substitution Principle (LSP)** - objects of a derived class should be able to replace objects of the base class without breaking the application.

## 🎯 What's Inside

This project contains **4 complete examples** demonstrating both LSP violations and proper implementations:

1. **Bird Hierarchy Problem** - The classic Penguin/Bird example
2. **Rectangle/Square Problem** - Geometric shapes and behavioral contracts
3. **ReadOnly Collection Trap** - Collection immutability issues
4. **Account Withdrawal Problem** - Banking system constraints

## 🚀 How to Run

```bash
dotnet build
dotnet run
```

Each demo shows:
- ❌ **BAD Example:** Violates LSP with unexpected behavior
- ✅ **GOOD Example:** Respects LSP with proper substitution

## 📚 Key Concepts Demonstrated

- ✅ Behavioral substitution (not just structural)
- ✅ Proper use of inheritance
- ✅ Interface segregation to avoid LSP violations
- ✅ Composition over inheritance when appropriate
- ✅ Contract-based design

## 📖 Article Series

This code accompanies the SOLID Principles article series on C# Corner.

**Author:** Naresh Kumar Katta  
**Platform:** C# Corner  
**Article:** Liskov Substitution Principle (LSP) in C#
