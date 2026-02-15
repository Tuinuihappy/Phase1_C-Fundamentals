namespace CSharpFundamentals.Helpers;

/// <summary>
/// Utility methods สำหรับจัดรูปแบบ Console Output ให้สวยงามและอ่านง่าย
/// </summary>
public static class ConsoleHelper
{
    // ═══════════════════════════════════════════════════════════════
    //  PrintTitle — แสดงหัวข้อบทเรียนแบบเด่นชัด
    // ═══════════════════════════════════════════════════════════════
    public static void PrintTitle(string title)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine();
        Console.WriteLine(new string('═', 60));
        Console.WriteLine($"  📘 {title}");
        Console.WriteLine(new string('═', 60));
        Console.ResetColor();
        Console.WriteLine();
    }

    // ═══════════════════════════════════════════════════════════════
    //  PrintSection — แสดงหัวข้อย่อย
    // ═══════════════════════════════════════════════════════════════
    public static void PrintSection(string section)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"  ▸ {section}");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"  {new string('─', 50)}");
        Console.ResetColor();
    }

    // ═══════════════════════════════════════════════════════════════
    //  PrintCode — แสดง code snippet พร้อมคำอธิบาย
    // ═══════════════════════════════════════════════════════════════
    public static void PrintCode(string description, string code)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("    // ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(description);
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"    {code}");
        Console.ResetColor();
    }

    // ═══════════════════════════════════════════════════════════════
    //  PrintResult — แสดงผลลัพธ์
    // ═══════════════════════════════════════════════════════════════
    public static void PrintResult(string label, object? value)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"    → {label}: ");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine(value?.ToString() ?? "null");
        Console.ResetColor();
    }

    // ═══════════════════════════════════════════════════════════════
    //  PrintWarning — แสดงข้อความเตือน
    // ═══════════════════════════════════════════════════════════════
    public static void PrintWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"    ⚠ {message}");
        Console.ResetColor();
    }

    // ═══════════════════════════════════════════════════════════════
    //  PrintSuccess — แสดงข้อความสำเร็จ
    // ═══════════════════════════════════════════════════════════════
    public static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"    ✔ {message}");
        Console.ResetColor();
    }

    // ═══════════════════════════════════════════════════════════════
    //  PrintNote — แสดงหมายเหตุ / คำอธิบายเพิ่มเติม
    // ═══════════════════════════════════════════════════════════════
    public static void PrintNote(string note)
    {
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine($"    💡 {note}");
        Console.ResetColor();
    }

    // ═══════════════════════════════════════════════════════════════
    //  Pause — หยุดรอให้ผู้ใช้กด Enter
    // ═══════════════════════════════════════════════════════════════
    public static void Pause()
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("    กด Enter เพื่อดำเนินการต่อ...");
        Console.ResetColor();
        Console.ReadLine();
    }
}
