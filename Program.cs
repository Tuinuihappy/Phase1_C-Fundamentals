using CSharpFundamentals.Helpers;
using CSharpFundamentals.Lessons;

// ═══════════════════════════════════════════════════════════════
//  🚀 C# Fundamentals — Phase 1: Interactive Learning Console
// ═══════════════════════════════════════════════════════════════

Console.OutputEncoding = System.Text.Encoding.UTF8;

bool running = true;

while (running)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine();
    Console.WriteLine("  ╔══════════════════════════════════════════════════════╗");
    Console.WriteLine("  ║    🚀 C# Fundamentals — Phase 1 Mastery Roadmap    ║");
    Console.WriteLine("  ║          Backend / Solution Architect Path          ║");
    Console.WriteLine("  ╚══════════════════════════════════════════════════════╝");
    Console.ResetColor();
    Console.WriteLine();

    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("  เลือกบทเรียน:");
    Console.ResetColor();
    Console.WriteLine();

    string[] lessons =
    [
        "📦 Lesson 01 — Data Types & Variables",
        "🔀 Lesson 02 — Control Flow",
        "⚙️  Lesson 03 — Methods & Parameters",
        "📝 Lesson 04 — String Manipulation",
        "📚 Lesson 05 — Collections",
        "🛡️  Lesson 06 — Error Handling",
        "💾 Lesson 07 — File I/O",
        "🔍 Lesson 08 — LINQ Fundamentals",
    ];

    for (int i = 0; i < lessons.Length; i++)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"    [{i + 1}] {lessons[i]}");
    }

    Console.ResetColor();
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("    [0] ออกจากโปรแกรม");
    Console.ResetColor();

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("  👉 เลือก: ");
    Console.ResetColor();

    var input = Console.ReadLine()?.Trim();

    switch (input)
    {
        case "1": Console.Clear(); Lesson01_DataTypes.Run(); ConsoleHelper.Pause(); break;
        case "2": Console.Clear(); Lesson02_ControlFlow.Run(); ConsoleHelper.Pause(); break;
        case "3": Console.Clear(); Lesson03_Methods.Run(); ConsoleHelper.Pause(); break;
        case "4": Console.Clear(); Lesson04_Strings.Run(); ConsoleHelper.Pause(); break;
        case "5": Console.Clear(); Lesson05_Collections.Run(); ConsoleHelper.Pause(); break;
        case "6": Console.Clear(); Lesson06_ErrorHandling.Run(); ConsoleHelper.Pause(); break;
        case "7": Console.Clear(); Lesson07_FileIO.Run(); ConsoleHelper.Pause(); break;
        case "8": Console.Clear(); Lesson08_Linq.Run(); ConsoleHelper.Pause(); break;

        case "0":
            running = false;
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine();
            Console.WriteLine("  👋 ขอบคุณที่เรียนรู้กับ C# Fundamentals!");
            Console.WriteLine("  💪 Keep coding, keep growing!");
            Console.WriteLine();
            Console.ResetColor();
            break;

        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("  ❌ กรุณาเลือก 0-8");
            Console.ResetColor();
            Thread.Sleep(1000);
            break;
    }
}
