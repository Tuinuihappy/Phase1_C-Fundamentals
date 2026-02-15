# 🚀 C# Fundamentals — Phase 1 Interactive Console

> **C# Mastery Roadmap — Backend / Solution Architect Path**

โปรเจกต์นี้เป็น Interactive Console Application สำหรับเรียนรู้พื้นฐาน C# ผ่านตัวอย่างที่รันได้จริง พร้อมคำอธิบายภาษาไทย

## 📋 บทเรียนทั้งหมด

| # | บทเรียน | เนื้อหาหลัก |
|---|---------|------------|
| 01 | **Data Types & Variables** | int, string, decimal, nullable, var, type conversion |
| 02 | **Control Flow** | if/else, switch expression, loops, pattern matching |
| 03 | **Methods & Parameters** | ref, out, params, overloading, local functions |
| 04 | **String Manipulation** | interpolation, StringBuilder, Span\<char\> |
| 05 | **Collections** | List, Dictionary, Queue, Stack, HashSet, Immutable |
| 06 | **Error Handling** | try/catch/finally, custom exceptions, exception filters |
| 07 | **File I/O** | StreamReader/Writer, File, Path, Directory |
| 08 | **LINQ Fundamentals** | Where, Select, GroupBy, OrderBy, Aggregate, deferred execution |

## 🚀 วิธีรัน

```bash
dotnet run
```

จะแสดง Main Menu ให้เลือกบทเรียน (1–8) แต่ละบทมีตัวอย่าง code พร้อมผลลัพธ์

## 📁 โครงสร้างโปรเจกต์

```
CSharpFundamentals/
├── Program.cs                    # Main menu
├── Helpers/
│   └── ConsoleHelper.cs          # Utility: formatted output
├── Exceptions/
│   └── CustomExceptions.cs       # Custom exception classes
└── Lessons/
    ├── Lesson01_DataTypes.cs
    ├── Lesson02_ControlFlow.cs
    ├── Lesson03_Methods.cs
    ├── Lesson04_Strings.cs
    ├── Lesson05_Collections.cs
    ├── Lesson06_ErrorHandling.cs
    ├── Lesson07_FileIO.cs
    └── Lesson08_Linq.cs
```

## 🛠️ Requirements

- .NET 8+ SDK
