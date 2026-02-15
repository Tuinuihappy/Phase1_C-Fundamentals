using CSharpFundamentals.Helpers;

namespace CSharpFundamentals.Lessons;

/// <summary>
/// 📘 Lesson 01: Data Types & Variables
/// เรียนรู้ชนิดข้อมูลพื้นฐานใน C# ทั้ง value types และ reference types
/// </summary>
public static class Lesson01_DataTypes
{
    public static void Run()
    {
        ConsoleHelper.PrintTitle("Lesson 01: Data Types & Variables");

        // ─────────────────────────────────────────────────
        //  1. Integer Types — ชนิดจำนวนเต็ม
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("1. Integer Types (ชนิดจำนวนเต็ม)");

        byte   byteVal   = 255;            // 0 ถึง 255 (8-bit)
        short  shortVal  = -32_768;        // -32,768 ถึง 32,767 (16-bit)
        int    intVal    = 2_147_483_647;  // -2.1B ถึง 2.1B (32-bit) — ใช้บ่อยสุด
        long   longVal   = 9_223_372_036_854_775_807L; // (64-bit)

        ConsoleHelper.PrintCode("byte (0-255)", $"byte byteVal = {byteVal};");
        ConsoleHelper.PrintResult("byteVal", byteVal);

        ConsoleHelper.PrintCode("short (-32K to 32K)", $"short shortVal = {shortVal};");
        ConsoleHelper.PrintResult("shortVal", shortVal);

        ConsoleHelper.PrintCode("int (ใช้บ่อยสุด, ~2.1 พันล้าน)", $"int intVal = {intVal};");
        ConsoleHelper.PrintResult("intVal", $"{intVal:N0}");

        ConsoleHelper.PrintCode("long (ใหญ่มาก)", $"long longVal = {longVal}L;");
        ConsoleHelper.PrintResult("longVal", $"{longVal:N0}");

        ConsoleHelper.PrintNote("ใช้ _ (underscore) คั่นตัวเลขได้เพื่อง่ายต่อการอ่าน เช่น 1_000_000");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  2. Floating-Point Types — ชนิดทศนิยม
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("2. Floating-Point Types (ชนิดทศนิยม)");

        float   floatVal   = 3.14f;         // 7 หลัก (32-bit) — ต้องมี f ต่อท้าย
        double  doubleVal  = 3.14159265359; // 15-16 หลัก (64-bit) — default
        decimal decimalVal = 19.99m;        // 28-29 หลัก (128-bit) — ใช้กับเงิน, ต้องมี m ต่อท้าย

        ConsoleHelper.PrintCode("float (7 หลัก, เร็ว, ใช้กับกราฟิก)", $"float floatVal = {floatVal}f;");
        ConsoleHelper.PrintResult("floatVal", floatVal);

        ConsoleHelper.PrintCode("double (15 หลัก, default)", $"double doubleVal = {doubleVal};");
        ConsoleHelper.PrintResult("doubleVal", doubleVal);

        ConsoleHelper.PrintCode("decimal (28 หลัก, แม่นยำ, ใช้กับเงิน!)", $"decimal decimalVal = {decimalVal}m;");
        ConsoleHelper.PrintResult("decimalVal", decimalVal);

        // สาธิตปัญหาความแม่นยำของ float/double
        double a = 0.1 + 0.2;
        decimal b = 0.1m + 0.2m;
        ConsoleHelper.PrintWarning($"double: 0.1 + 0.2 = {a} (ไม่ตรง!)");
        ConsoleHelper.PrintSuccess($"decimal: 0.1 + 0.2 = {b} (ตรง!)");
        ConsoleHelper.PrintNote("ใช้ decimal สำหรับการคำนวณเงินเสมอ!");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  3. Boolean & Char — ชนิด logic และตัวอักษร
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("3. Boolean & Char");

        bool isActive = true;
        char grade = 'A';
        char thaiChar = 'ก';   // C# รองรับ Unicode

        ConsoleHelper.PrintCode("bool — true/false", $"bool isActive = {isActive};");
        ConsoleHelper.PrintResult("isActive", isActive);

        ConsoleHelper.PrintCode("char — ตัวอักษร 1 ตัว (Unicode)", $"char grade = '{grade}';");
        ConsoleHelper.PrintResult("grade", grade);

        ConsoleHelper.PrintCode("char ภาษาไทยก็ได้!", $"char thaiChar = '{thaiChar}';");
        ConsoleHelper.PrintResult("thaiChar", thaiChar);
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  4. String — ข้อความ (Reference Type)
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("4. String (Reference Type)");

        string name = "สมชาย";
        string greeting = $"สวัสดีครับ คุณ{name}!";     // String Interpolation
        string path = @"C:\Users\Documents\file.txt";   // Verbatim String
        string json = """
                       {
                           "name": "สมชาย",
                           "age": 30
                       }
                       """;  // Raw String Literal (C# 11+)

        ConsoleHelper.PrintCode("String Interpolation", "string greeting = $\"สวัสดีครับ คุณ{name}!\";");
        ConsoleHelper.PrintResult("greeting", greeting);

        ConsoleHelper.PrintCode("Verbatim String (@)", @"string path = @""C:\Users\Documents\file.txt"";");
        ConsoleHelper.PrintResult("path", path);

        ConsoleHelper.PrintCode("Raw String Literal (C# 11+)", "สามารถเขียน JSON/XML ได้โดยไม่ต้อง escape");
        ConsoleHelper.PrintResult("json", json.Trim());
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  5. var & Nullable Types
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("5. var & Nullable Types");

        // var — compiler กำหนด type ให้อัตโนมัติ (Implicit Typing)
        var count = 42;           // compiler รู้ว่าเป็น int
        var message = "Hello";    // compiler รู้ว่าเป็น string
        var price = 19.99m;       // compiler รู้ว่าเป็น decimal

        ConsoleHelper.PrintCode("var (Implicit Typing)", "var count = 42; // compiler รู้ว่าเป็น int");
        ConsoleHelper.PrintResult("count type", count.GetType().Name);
        ConsoleHelper.PrintResult("message type", message.GetType().Name);
        ConsoleHelper.PrintResult("price type", price.GetType().Name);

        // Nullable Types — ค่าที่เป็น null ได้
        int? nullableInt = null;         // int ที่เป็น null ได้
        double? nullableDouble = 3.14;   // มีค่า

        ConsoleHelper.PrintCode("Nullable (T?)", "int? nullableInt = null;");
        ConsoleHelper.PrintResult("nullableInt", nullableInt);
        ConsoleHelper.PrintResult("nullableInt.HasValue", nullableInt.HasValue);
        ConsoleHelper.PrintResult("nullableDouble", nullableDouble);
        ConsoleHelper.PrintResult("nullableDouble.HasValue", nullableDouble.HasValue);

        // Null-Coalescing Operator
        int safeValue = nullableInt ?? -1;    // ถ้า null ใช้ -1 แทน
        ConsoleHelper.PrintCode("Null-Coalescing (??)", "int safeValue = nullableInt ?? -1;");
        ConsoleHelper.PrintResult("safeValue", safeValue);
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  6. Type Conversion — การแปลงชนิดข้อมูล
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("6. Type Conversion (การแปลงชนิด)");

        // Implicit Conversion (ปลอดภัย, ไม่สูญเสียข้อมูล)
        int num = 100;
        long bigNum = num;          // int → long อัตโนมัติ
        double dblNum = num;        // int → double อัตโนมัติ

        ConsoleHelper.PrintCode("Implicit (อัตโนมัติ)", "long bigNum = num; // int → long");
        ConsoleHelper.PrintResult("bigNum", bigNum);

        // Explicit Conversion (Cast — อาจสูญเสียข้อมูล)
        double pi = 3.14159;
        int truncated = (int)pi;    // ตัดทศนิยมทิ้ง!

        ConsoleHelper.PrintCode("Explicit Cast", "int truncated = (int)3.14159;");
        ConsoleHelper.PrintResult("truncated", truncated);
        ConsoleHelper.PrintWarning("Explicit cast อาจทำให้สูญเสียข้อมูล!");

        // Parse & TryParse
        string numberStr = "12345";
        int parsed = int.Parse(numberStr);

        string badStr = "abc";
        bool success = int.TryParse(badStr, out int result);

        ConsoleHelper.PrintCode("int.Parse()", $"""int parsed = int.Parse("{numberStr}");""");
        ConsoleHelper.PrintResult("parsed", parsed);

        ConsoleHelper.PrintCode("int.TryParse() — ปลอดภัยกว่า", $"""int.TryParse("{badStr}", out int result);""");
        ConsoleHelper.PrintResult("success", success);
        ConsoleHelper.PrintResult("result", result);
        ConsoleHelper.PrintNote("ใช้ TryParse แทน Parse เสมอเมื่อรับ input จากภายนอก!");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  7. Constants & Read-only
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("7. Constants & Read-only");

        const double Pi = 3.14159265358979;  // Compile-time constant
        // const ต้องกำหนดค่าตอนประกาศ และเปลี่ยนค่าไม่ได้

        ConsoleHelper.PrintCode("const (Compile-time)", "const double Pi = 3.14159265358979;");
        ConsoleHelper.PrintResult("Pi", Pi);
        ConsoleHelper.PrintNote("const = compile-time, readonly = runtime (ใช้ใน field ของ class)");

        ConsoleHelper.PrintSection("🎉 จบ Lesson 01 — สรุป");
        ConsoleHelper.PrintNote("Value Types: int, double, decimal, bool, char, struct, enum → เก็บใน Stack");
        ConsoleHelper.PrintNote("Reference Types: string, class, array, object → เก็บใน Heap");
        ConsoleHelper.PrintNote("ใช้ decimal สำหรับเงิน, TryParse สำหรับ input, var เมื่อ type ชัดเจน");
    }
}
