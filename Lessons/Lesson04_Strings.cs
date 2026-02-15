using System.Text;
using CSharpFundamentals.Helpers;

namespace CSharpFundamentals.Lessons;

/// <summary>
/// 📘 Lesson 04: String Manipulation
/// เรียนรู้การจัดการ String ทุกรูปแบบใน C#
/// </summary>
public static class Lesson04_Strings
{
    public static void Run()
    {
        ConsoleHelper.PrintTitle("Lesson 04: String Manipulation");

        // ─────────────────────────────────────────────────
        //  1. String Basics — ความรู้พื้นฐาน
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("1. String Basics");

        string name = "สมชาย ใจดี";

        ConsoleHelper.PrintCode("Length", $"name.Length");
        ConsoleHelper.PrintResult("Length", name.Length);

        ConsoleHelper.PrintCode("Indexer", "name[0] — ตัวอักษรตัวแรก");
        ConsoleHelper.PrintResult("name[0]", name[0]);

        ConsoleHelper.PrintCode("Substring", "name.Substring(0, 5)");
        ConsoleHelper.PrintResult("Substring(0, 5)", name.Substring(0, 5));

        // String เป็น Immutable — เปลี่ยนค่าไม่ได้!
        string upper = name.ToUpper();
        ConsoleHelper.PrintCode("Immutable!", "string upper = name.ToUpper(); // name ไม่เปลี่ยน");
        ConsoleHelper.PrintResult("name (ไม่เปลี่ยน)", name);
        ConsoleHelper.PrintResult("upper (ค่าใหม่)", upper);
        ConsoleHelper.PrintNote("String เป็น Immutable — ทุก operation สร้าง string ใหม่เสมอ!");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  2. String Interpolation — วิธีต่อ string ที่ดีที่สุด
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("2. String Interpolation ($)");

        string firstName = "สมชาย";
        int age = 30;
        decimal salary = 55_000.50m;

        // แบบมี format specifier
        ConsoleHelper.PrintCode("พื้นฐาน", "$\"ชื่อ: {firstName}, อายุ: {age}\"");
        ConsoleHelper.PrintResult("Basic", $"ชื่อ: {firstName}, อายุ: {age}");

        ConsoleHelper.PrintCode("Format: สกุลเงิน", "$\"{salary:C}\"");
        ConsoleHelper.PrintResult("Currency", $"{salary:C}");

        ConsoleHelper.PrintCode("Format: ตัวเลข", "$\"{salary:N2}\"");
        ConsoleHelper.PrintResult("Number", $"{salary:N2}");

        ConsoleHelper.PrintCode("Format: วันที่", "$\"{DateTime.Now:yyyy-MM-dd HH:mm}\"");
        ConsoleHelper.PrintResult("DateTime", $"{DateTime.Now:yyyy-MM-dd HH:mm}");

        ConsoleHelper.PrintCode("Alignment", "$\"{name,20}\" — จัดชิดขวา 20 ตัว");
        ConsoleHelper.PrintResult("Right-aligned", $"|{firstName,20}|");
        ConsoleHelper.PrintResult("Left-aligned", $"|{firstName,-20}|");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  3. Common String Methods
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("3. Common String Methods");

        string text = "  Hello, C# World!  ";

        ConsoleHelper.PrintResult("Trim()", $"'{text.Trim()}'");
        ConsoleHelper.PrintResult("TrimStart()", $"'{text.TrimStart()}'");
        ConsoleHelper.PrintResult("ToLower()", text.Trim().ToLower());
        ConsoleHelper.PrintResult("ToUpper()", text.Trim().ToUpper());
        ConsoleHelper.PrintResult("Contains(\"C#\")", text.Contains("C#"));
        ConsoleHelper.PrintResult("StartsWith(\"  Hello\")", text.StartsWith("  Hello"));
        ConsoleHelper.PrintResult("IndexOf(\"C#\")", text.IndexOf("C#"));
        ConsoleHelper.PrintResult("Replace(\"World\", \"Thailand\")", text.Trim().Replace("World", "Thailand"));
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  4. Split & Join — แยกและรวม
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("4. Split & Join");

        string csv = "แอปเปิ้ล,กล้วย,ส้ม,องุ่น,มะม่วง";
        string[] fruits = csv.Split(',');

        ConsoleHelper.PrintCode("Split(',')", "แยก string ด้วย comma");
        for (int i = 0; i < fruits.Length; i++)
        {
            ConsoleHelper.PrintResult($"  [{i}]", fruits[i]);
        }

        string joined = string.Join(" | ", fruits);
        ConsoleHelper.PrintCode("string.Join()", "รวมกลับด้วย \" | \"");
        ConsoleHelper.PrintResult("Join", joined);
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  5. StringBuilder — ต่อ string จำนวนมาก
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("5. StringBuilder (สำหรับต่อ string จำนวนมาก)");

        ConsoleHelper.PrintCode("ปัญหา", "string + string สร้าง object ใหม่ทุกครั้ง = ช้ามาก!");
        ConsoleHelper.PrintNote("ทุกครั้งที่ + string จะสร้าง string ใหม่ใน memory → O(n²)");

        // สาธิต StringBuilder
        var sb = new StringBuilder();
        sb.AppendLine("📋 รายการสั่งซื้อ");
        sb.AppendLine(new string('─', 30));
        sb.AppendLine("  1. กาแฟลาเต้     ฿75.00");
        sb.AppendLine("  2. เค้กช็อกโกแลต   ฿120.00");
        sb.AppendLine("  3. ครัวซองต์      ฿65.00");
        sb.AppendLine(new string('─', 30));
        sb.AppendLine("  รวม             ฿260.00");

        ConsoleHelper.PrintCode("StringBuilder", "var sb = new StringBuilder(); sb.AppendLine(\"...\");");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(sb.ToString());
        Console.ResetColor();

        // Performance comparison concept
        ConsoleHelper.PrintNote("กฎ: ต่อ string < 5 ครั้ง → ใช้ + หรือ $\"\" ได้");
        ConsoleHelper.PrintNote("กฎ: ต่อ string > 5 ครั้งหรือในลูป → ใช้ StringBuilder เสมอ!");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  6. Span<char> — High-Performance (C# 7.2+)
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("6. Span<char> — High-Performance String Processing");

        string fullName = "นายสมชาย ใจดี";

        // ใช้ Span แทน Substring เพื่อไม่ alloc memory ใหม่
        ReadOnlySpan<char> titleSpan = fullName.AsSpan(0, 3);    // "นาย"
        ReadOnlySpan<char> nameSpan = fullName.AsSpan(3);         // "สมชาย ใจดี"

        ConsoleHelper.PrintCode("AsSpan()", "ReadOnlySpan<char> span = str.AsSpan(0, 3);");
        ConsoleHelper.PrintResult("titleSpan", titleSpan.ToString());
        ConsoleHelper.PrintResult("nameSpan", nameSpan.ToString());
        ConsoleHelper.PrintNote("Span ไม่ allocate memory ใหม่ — เป็น 'window' เข้าไปดู string เดิม");
        ConsoleHelper.PrintNote("ใช้ Span เมื่อต้อง parse string จำนวนมาก/performance-critical");

        ConsoleHelper.PrintSection("🎉 จบ Lesson 04 — สรุป");
        ConsoleHelper.PrintNote("String Immutable — ทุก operation สร้าง object ใหม่");
        ConsoleHelper.PrintNote("$\"\" Interpolation — วิธีต่อ string ที่ดีที่สุดสำหรับงานทั่วไป");
        ConsoleHelper.PrintNote("StringBuilder — ใช้เมื่อต่อ string ในลูปหรือ > 5 ครั้ง");
        ConsoleHelper.PrintNote("Span<char> — zero-allocation, ใช้ใน hot path / high-perf scenarios");
    }
}
