using CSharpFundamentals.Helpers;

namespace CSharpFundamentals.Lessons;

/// <summary>
/// 📘 Lesson 02: Control Flow
/// เรียนรู้การควบคุมลำดับการทำงานด้วย if/else, switch, loops, pattern matching
/// </summary>
public static class Lesson02_ControlFlow
{
    public static void Run()
    {
        ConsoleHelper.PrintTitle("Lesson 02: Control Flow (การควบคุมลำดับการทำงาน)");

        // ─────────────────────────────────────────────────
        //  1. if / else if / else
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("1. if / else if / else");

        int score = 85;
        string grade;

        if (score >= 90)
            grade = "A";
        else if (score >= 80)
            grade = "B";
        else if (score >= 70)
            grade = "C";
        else if (score >= 60)
            grade = "D";
        else
            grade = "F";

        ConsoleHelper.PrintCode("เช็คเกรดจากคะแนน", $"int score = {score};");
        ConsoleHelper.PrintResult("grade", grade);

        // Ternary Operator — เขียนสั้นแทน if/else
        string status = score >= 50 ? "ผ่าน" : "ไม่ผ่าน";
        ConsoleHelper.PrintCode("Ternary Operator (?:)", "string status = score >= 50 ? \"ผ่าน\" : \"ไม่ผ่าน\";");
        ConsoleHelper.PrintResult("status", status);
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  2. switch Statement & Expression
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("2. switch Statement & Expression");

        // switch แบบดั้งเดิม
        string dayOfWeek = "Monday";
        string dayType;

        switch (dayOfWeek)
        {
            case "Saturday":
            case "Sunday":
                dayType = "วันหยุด 🎉";
                break;
            default:
                dayType = "วันทำงาน 💼";
                break;
        }

        ConsoleHelper.PrintCode("switch statement (แบบดั้งเดิม)", $"switch (\"{dayOfWeek}\") => ...");
        ConsoleHelper.PrintResult("dayType", dayType);

        // switch Expression (C# 8+) — เขียนสั้นกว่ามาก!
        int month = 2;
        string season = month switch
        {
            >= 3 and <= 5  => "ฤดูร้อน ☀️",
            >= 6 and <= 10 => "ฤดูฝน 🌧️",
            11 or 12 or 1 or 2 => "ฤดูหนาว ❄️",
            _ => "ไม่ทราบ"
        };

        ConsoleHelper.PrintCode("switch Expression (C# 8+)", "month switch { >= 3 and <= 5 => \"ฤดูร้อน\", ... }");
        ConsoleHelper.PrintResult($"เดือน {month}", season);
        ConsoleHelper.PrintNote("switch expression สั้นกว่า, return ค่าได้, ใช้ pattern matching ได้!");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  3. for Loop
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("3. for Loop");

        ConsoleHelper.PrintCode("สูตรคูณแม่ 5 (ย่อ)", "for (int i = 1; i <= 12; i++)");
        for (int i = 1; i <= 12; i++)
        {
            ConsoleHelper.PrintResult($"5 x {i,2}", $"{5 * i,3}");
        }
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  4. while & do-while
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("4. while & do-while");

        // while — เช็คเงื่อนไขก่อนทำ
        ConsoleHelper.PrintCode("while — นับถอยหลัง", "while (countdown > 0) { countdown--; }");
        int countdown = 5;
        while (countdown > 0)
        {
            ConsoleHelper.PrintResult("countdown", $"{countdown} ...");
            countdown--;
        }
        ConsoleHelper.PrintSuccess("🚀 ปล่อยจรวด!");

        // do-while — ทำก่อนอย่างน้อย 1 ครั้ง แล้วค่อยเช็ค
        ConsoleHelper.PrintCode("do-while", "do { ... } while (condition); // ทำอย่างน้อย 1 ครั้ง");
        ConsoleHelper.PrintNote("do-while ต่างจาก while ตรงที่จะทำงานอย่างน้อย 1 ครั้งเสมอ");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  5. foreach — วนลูปใน Collection
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("5. foreach — วนลูปใน Collection");

        string[] fruits = { "🍎 แอปเปิ้ล", "🍌 กล้วย", "🍊 ส้ม", "🍇 องุ่น", "🍓 สตรอว์เบอร์รี" };

        ConsoleHelper.PrintCode("foreach", "foreach (var fruit in fruits) { ... }");
        foreach (var fruit in fruits)
        {
            ConsoleHelper.PrintResult("fruit", fruit);
        }

        ConsoleHelper.PrintNote("foreach ใช้กับทุก IEnumerable — List, Array, Dictionary ฯลฯ");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  6. break, continue, return
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("6. break, continue, return");

        ConsoleHelper.PrintCode("break — หยุดลูปทันที", "หาเลขคู่ตัวแรกที่ > 10");
        int[] numbers = { 3, 7, 11, 14, 18, 22 };
        foreach (var n in numbers)
        {
            if (n % 2 == 0 && n > 10)
            {
                ConsoleHelper.PrintResult("พบเลขคู่ตัวแรก > 10", n);
                break;  // หยุดเมื่อเจอ
            }
        }

        ConsoleHelper.PrintCode("continue — ข้ามรอบนี้ ไปรอบถัดไป", "ข้ามเลขคี่ แสดงเฉพาะเลขคู่");
        for (int i = 1; i <= 10; i++)
        {
            if (i % 2 != 0) continue;  // ข้ามเลขคี่
            Console.Write($"    {i} ");
        }
        Console.WriteLine();
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  7. Pattern Matching (C# 9+)
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("7. Pattern Matching (C# 9+)");

        object[] mixedData = { 42, "Hello", 3.14, true, null!, 'A', 100L };

        ConsoleHelper.PrintCode("Type Pattern", "obj is int n => ตรวจ type + ดึงค่า");
        foreach (var obj in mixedData)
        {
            string description = obj switch
            {
                int n when n > 50    => $"int ใหญ่กว่า 50: {n}",
                int n                => $"int: {n}",
                string s             => $"string: \"{s}\" (ความยาว {s.Length})",
                double d             => $"double: {d}",
                bool b               => $"bool: {b}",
                char c               => $"char: '{c}'",
                null                 => "null ❌",
                _                    => $"ชนิดอื่น: {obj.GetType().Name}"
            };
            ConsoleHelper.PrintResult("  ", description);
        }

        // Relational & Logical Patterns
        ConsoleHelper.PrintCode("Relational Pattern", "age is >= 18 and < 65 => \"วัยทำงาน\"");
        int age = 30;
        string ageGroup = age switch
        {
            < 0           => "ไม่ถูกต้อง",
            < 13          => "เด็ก 👶",
            >= 13 and < 18 => "วัยรุ่น 🧑",
            >= 18 and < 60 => "วัยทำงาน 💼",
            >= 60         => "วัยเกษียณ 🧓"
        };
        ConsoleHelper.PrintResult($"อายุ {age}", ageGroup);

        ConsoleHelper.PrintSection("🎉 จบ Lesson 02 — สรุป");
        ConsoleHelper.PrintNote("if/else — เงื่อนไขง่ายๆ สองทาง");
        ConsoleHelper.PrintNote("switch expression — หลายเงื่อนไข + pattern matching (C# 8+)");
        ConsoleHelper.PrintNote("for — วนลูปแบบรู้จำนวนรอบ | foreach — วนใน collection");
        ConsoleHelper.PrintNote("Pattern matching — ทรงพลังมากใน C# 9+ ควรหัดใช้ให้คล่อง!");
    }
}
