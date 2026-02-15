using CSharpFundamentals.Helpers;

namespace CSharpFundamentals.Lessons;

/// <summary>
/// 📘 Lesson 03: Methods & Parameters
/// เรียนรู้การสร้าง method, parameter types, overloading, local functions
/// </summary>
public static class Lesson03_Methods
{
    public static void Run()
    {
        ConsoleHelper.PrintTitle("Lesson 03: Methods & Parameters");

        // ─────────────────────────────────────────────────
        //  1. Basic Methods — การสร้าง method พื้นฐาน
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("1. Basic Methods");

        ConsoleHelper.PrintCode("void method — ไม่มีค่า return", "void Greet(string name) { ... }");
        Greet("สมชาย");

        ConsoleHelper.PrintCode("method ที่ return ค่า", "int Add(int a, int b) => a + b;");
        int sum = Add(10, 20);
        ConsoleHelper.PrintResult("Add(10, 20)", sum);
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  2. ref Parameter — ส่ง reference ให้แก้ไขค่าต้นฉบับ
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("2. ref Parameter (ส่ง reference)");

        int x = 10;
        ConsoleHelper.PrintResult("x ก่อนเรียก DoubleIt", x);

        DoubleIt(ref x);   // ส่ง reference — method แก้ไขค่า x ได้
        ConsoleHelper.PrintCode("ref", "void DoubleIt(ref int value) { value *= 2; }");
        ConsoleHelper.PrintResult("x หลังเรียก DoubleIt(ref x)", x);
        ConsoleHelper.PrintNote("ref: ตัวแปรต้องเริ่มต้นค่าก่อนส่ง, method แก้ไขค่าต้นฉบับได้");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  3. out Parameter — ส่งค่ากลับหลายตัว
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("3. out Parameter (ส่งค่ากลับหลายตัว)");

        ConsoleHelper.PrintCode("out", "bool TryDivide(int a, int b, out double result)");
        if (TryDivide(10, 3, out double result))
        {
            ConsoleHelper.PrintResult("10 / 3", $"{result:F4}");
        }

        if (!TryDivide(10, 0, out double result2))
        {
            ConsoleHelper.PrintWarning("10 / 0 — หารด้วย 0 ไม่ได้!");
        }

        ConsoleHelper.PrintNote("out: ไม่ต้องเริ่มต้นค่าก่อนส่ง, method ต้อง assign ค่าให้");
        ConsoleHelper.PrintNote("Pattern นี้ใช้บ่อยมาก เช่น int.TryParse(), Dictionary.TryGetValue()");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  4. params — รับ argument ไม่จำกัดจำนวน
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("4. params (รับ argument ไม่จำกัดจำนวน)");

        ConsoleHelper.PrintCode("params", "int Sum(params int[] numbers) => numbers.Sum();");
        ConsoleHelper.PrintResult("Sum(1, 2, 3)", Sum(1, 2, 3));
        ConsoleHelper.PrintResult("Sum(10, 20, 30, 40, 50)", Sum(10, 20, 30, 40, 50));
        ConsoleHelper.PrintResult("Sum() — ไม่ส่งอะไรก็ได้", Sum());

        ConsoleHelper.PrintNote("params ต้องเป็น parameter ตัวสุดท้ายเสมอ");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  5. Optional Parameters & Named Arguments
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("5. Optional Parameters & Named Arguments");

        ConsoleHelper.PrintCode("Optional parameter", "string FormatName(string first, string last, string title = \"คุณ\")");
        ConsoleHelper.PrintResult("FormatName(\"ชาย\", \"ใจดี\")", FormatName("ชาย", "ใจดี"));
        ConsoleHelper.PrintResult("FormatName(\"ชาย\", \"ใจดี\", \"ดร.\")", FormatName("ชาย", "ใจดี", "ดร."));

        // Named Arguments — ระบุชื่อ parameter เพื่อความชัดเจน
        ConsoleHelper.PrintCode("Named Arguments", "FormatName(last: \"ใจดี\", first: \"ชาย\")");
        ConsoleHelper.PrintResult("Named args", FormatName(last: "ใจดี", first: "ชาย", title: "ศ.ดร."));

        ConsoleHelper.PrintNote("Named arguments ช่วยให้ code อ่านง่ายขึ้น โดยเฉพาะเวลามี parameter เยอะ");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  6. Method Overloading — ชื่อเดียว หลาย signature
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("6. Method Overloading");

        ConsoleHelper.PrintCode("Overloading", "ชื่อ method เดียวกัน แต่ parameter ต่างกัน");
        ConsoleHelper.PrintResult("Calculate(10, 20)", Calculate(10, 20));
        ConsoleHelper.PrintResult("Calculate(10.5, 20.3)", Calculate(10.5, 20.3));
        ConsoleHelper.PrintResult("Calculate(10, 20, 30)", Calculate(10, 20, 30));

        ConsoleHelper.PrintNote("Compiler เลือก overload ที่ตรงกับ argument types ให้อัตโนมัติ");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  7. Expression-Bodied Members
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("7. Expression-Bodied Members (=>)");

        ConsoleHelper.PrintCode("Arrow syntax", "int Square(int n) => n * n;");
        ConsoleHelper.PrintResult("Square(7)", Square(7));
        ConsoleHelper.PrintResult("IsEven(42)", IsEven(42));
        ConsoleHelper.PrintResult("IsEven(7)", IsEven(7));

        ConsoleHelper.PrintNote("ใช้ => สำหรับ method สั้นๆ ที่มี expression เดียว");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  8. Local Functions — ฟังก์ชันภายใน method
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("8. Local Functions");

        ConsoleHelper.PrintCode("Local function", "ฟังก์ชันที่ประกาศภายใน method อื่น — ใช้ได้เฉพาะใน scope นั้น");

        // สาธิต: คำนวณ Fibonacci ด้วย local function
        int fibResult = Fibonacci(10);

        int Fibonacci(int n)
        {
            if (n <= 1) return n;

            // static local function — ไม่สามารถเข้าถึงตัวแปรภายนอกได้
            return Fib(n);

            static int Fib(int num)
            {
                int a = 0, b = 1;
                for (int i = 2; i <= num; i++)
                {
                    int temp = a + b;
                    a = b;
                    b = temp;
                }
                return b;
            }
        }

        ConsoleHelper.PrintResult("Fibonacci(10)", fibResult);
        ConsoleHelper.PrintNote("Local functions ดีกว่า private method เมื่อใช้แค่ใน scope เดียว");
        ConsoleHelper.PrintNote("static local function — ไม่ capture ตัวแปรภายนอก (performance ดีกว่า)");

        ConsoleHelper.PrintSection("🎉 จบ Lesson 03 — สรุป");
        ConsoleHelper.PrintNote("ref — ส่ง reference (ต้อง init ก่อน) | out — return หลายค่า (ต้อง assign)");
        ConsoleHelper.PrintNote("params — รับ args ไม่จำกัด | optional — ค่า default | named — ระบุชื่อ");
        ConsoleHelper.PrintNote("Overloading — ชื่อเดียว ทำหลายอย่าง | Local Function — encapsulation ดี");
    }

    // ── Helper Methods ──

    static void Greet(string name)
    {
        ConsoleHelper.PrintResult("Greet", $"สวัสดีครับ คุณ{name}! 👋");
    }

    static int Add(int a, int b) => a + b;

    static void DoubleIt(ref int value) => value *= 2;

    static bool TryDivide(int a, int b, out double result)
    {
        if (b == 0)
        {
            result = 0;
            return false;
        }
        result = (double)a / b;
        return true;
    }

    static int Sum(params int[] numbers) => numbers.Sum();

    static string FormatName(string first, string last, string title = "คุณ")
        => $"{title}{first} {last}";

    // Overloaded methods
    static int Calculate(int a, int b) => a + b;
    static double Calculate(double a, double b) => a + b;
    static int Calculate(int a, int b, int c) => a + b + c;

    static int Square(int n) => n * n;
    static bool IsEven(int n) => n % 2 == 0;
}
