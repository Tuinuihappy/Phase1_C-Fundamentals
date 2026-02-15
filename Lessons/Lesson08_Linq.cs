using CSharpFundamentals.Helpers;

namespace CSharpFundamentals.Lessons;

public static class Lesson08_Linq
{
    // ── Sample Data ──
    record Product(string Name, string Category, decimal Price, int Stock);

    static readonly List<Product> Products =
    [
        new("ลาเต้", "กาแฟ", 75m, 50),
        new("อเมริกาโน่", "กาแฟ", 55m, 30),
        new("คาปูชิโน่", "กาแฟ", 80m, 25),
        new("มอคค่า", "กาแฟ", 85m, 15),
        new("ชาเขียว", "ชา", 60m, 40),
        new("ชาไทย", "ชา", 55m, 35),
        new("ชามะนาว", "ชา", 45m, 45),
        new("สมูทตี้มะม่วง", "ปั่น", 90m, 20),
        new("สมูทตี้สตรอว์เบอร์รี", "ปั่น", 95m, 10),
        new("โกโก้", "อื่นๆ", 65m, 30),
    ];

    public static void Run()
    {
        ConsoleHelper.PrintTitle("Lesson 08: LINQ Fundamentals");
        ConsoleHelper.PrintNote($"Sample data: {Products.Count} เมนูเครื่องดื่ม");
        ConsoleHelper.Pause();

        // ─── 1. Where — กรอง ───
        ConsoleHelper.PrintSection("1. Where (กรองข้อมูล)");

        var expensiveDrinks = Products.Where(p => p.Price >= 80);

        ConsoleHelper.PrintCode("Method Syntax", "Products.Where(p => p.Price >= 80)");
        foreach (var p in expensiveDrinks)
            ConsoleHelper.PrintResult($"  {p.Name}", $"฿{p.Price}");

        // Query Syntax (แบบ SQL-like)
        var cheapDrinks = from p in Products
                          where p.Price < 60
                          select p;

        ConsoleHelper.PrintCode("Query Syntax", "from p in Products where p.Price < 60 select p");
        foreach (var p in cheapDrinks)
            ConsoleHelper.PrintResult($"  {p.Name}", $"฿{p.Price}");
        ConsoleHelper.Pause();

        // ─── 2. Select — แปลงข้อมูล ───
        ConsoleHelper.PrintSection("2. Select (แปลง/Projection)");

        var menuDisplay = Products.Select(p => $"☕ {p.Name} — ฿{p.Price}");

        ConsoleHelper.PrintCode("Select", "Products.Select(p => $\"{p.Name} — ฿{p.Price}\")");
        foreach (var item in menuDisplay)
            ConsoleHelper.PrintResult("  ", item);

        // Anonymous Type
        var summary = Products.Select(p => new { p.Name, Total = p.Price * p.Stock });
        ConsoleHelper.PrintCode("Anonymous Type", "Products.Select(p => new { p.Name, Total = p.Price * p.Stock })");
        foreach (var s in summary.Take(3))
            ConsoleHelper.PrintResult($"  {s.Name}", $"฿{s.Total:N2}");
        ConsoleHelper.Pause();

        // ─── 3. OrderBy / ThenBy ───
        ConsoleHelper.PrintSection("3. OrderBy / OrderByDescending / ThenBy");

        var sorted = Products
            .OrderBy(p => p.Category)
            .ThenByDescending(p => p.Price);

        ConsoleHelper.PrintCode("Chaining", ".OrderBy(p => p.Category).ThenByDescending(p => p.Price)");
        foreach (var p in sorted)
            ConsoleHelper.PrintResult($"  [{p.Category}] {p.Name}", $"฿{p.Price}");
        ConsoleHelper.Pause();

        // ─── 4. GroupBy ───
        ConsoleHelper.PrintSection("4. GroupBy (จัดกลุ่ม)");

        var groups = Products.GroupBy(p => p.Category);

        ConsoleHelper.PrintCode("GroupBy", "Products.GroupBy(p => p.Category)");
        foreach (var group in groups)
        {
            ConsoleHelper.PrintResult($"  📁 {group.Key}", $"({group.Count()} รายการ)");
            foreach (var p in group)
                Console.WriteLine($"        → {p.Name}: ฿{p.Price}");
        }
        ConsoleHelper.Pause();

        // ─── 5. Aggregate Functions ───
        ConsoleHelper.PrintSection("5. Aggregate: Count, Sum, Average, Min, Max");

        ConsoleHelper.PrintResult("Count()", Products.Count);
        ConsoleHelper.PrintResult("Sum(Price)", $"฿{Products.Sum(p => p.Price):N2}");
        ConsoleHelper.PrintResult("Average(Price)", $"฿{Products.Average(p => p.Price):N2}");
        ConsoleHelper.PrintResult("Min(Price)", $"฿{Products.Min(p => p.Price):N2}");
        ConsoleHelper.PrintResult("Max(Price)", $"฿{Products.Max(p => p.Price):N2}");

        // Custom Aggregate
        var totalValue = Products.Aggregate(0m, (total, p) => total + (p.Price * p.Stock));
        ConsoleHelper.PrintCode("Aggregate (custom)", ".Aggregate(0m, (total, p) => total + p.Price * p.Stock)");
        ConsoleHelper.PrintResult("มูลค่าสินค้าทั้งหมด", $"฿{totalValue:N2}");
        ConsoleHelper.Pause();

        // ─── 6. First, Single, Any, All ───
        ConsoleHelper.PrintSection("6. First / FirstOrDefault / Single / Any / All");

        ConsoleHelper.PrintResult("First()", Products.First().Name);
        ConsoleHelper.PrintResult("First(p => p.Category == \"ชา\")", Products.First(p => p.Category == "ชา").Name);
        ConsoleHelper.PrintResult("FirstOrDefault(p => p.Price > 200)", Products.FirstOrDefault(p => p.Price > 200)?.Name ?? "null");
        ConsoleHelper.PrintResult("Any(p => p.Price > 90)", Products.Any(p => p.Price > 90));
        ConsoleHelper.PrintResult("All(p => p.Stock > 0)", Products.All(p => p.Stock > 0));
        ConsoleHelper.PrintNote("First — throw ถ้าไม่มี | FirstOrDefault — return null/default");
        ConsoleHelper.Pause();

        // ─── 7. Method Chaining ───
        ConsoleHelper.PrintSection("7. Method Chaining (ต่อท่อ — Power of LINQ!)");

        ConsoleHelper.PrintCode("Real-world example", "สินค้าหมวดกาแฟ ราคา > 60 เรียงจากแพงสุด 3 อันดับ");

        var topCoffees = Products
            .Where(p => p.Category == "กาแฟ")
            .Where(p => p.Price > 60)
            .OrderByDescending(p => p.Price)
            .Take(3)
            .Select(p => $"🏆 {p.Name} — ฿{p.Price}");

        foreach (var c in topCoffees)
            ConsoleHelper.PrintResult("  ", c);
        ConsoleHelper.Pause();

        // ─── 8. Deferred Execution ───
        ConsoleHelper.PrintSection("8. Deferred Execution (สำคัญมาก!)");

        var query = Products.Where(p => p.Price > 70); // ยังไม่ทำงาน!
        ConsoleHelper.PrintCode("Deferred", "var query = Products.Where(p => p.Price > 70); // ยังไม่ execute!");
        ConsoleHelper.PrintNote("LINQ query ไม่ execute จนกว่าจะ enumerate (foreach, ToList, Count)");
        ConsoleHelper.PrintNote("ToList(), ToArray() → force execute ทันที (materialize)");

        var materialized = query.ToList(); // execute ตอนนี้!
        ConsoleHelper.PrintResult("query.ToList().Count", materialized.Count);

        // ─── สรุป ───
        ConsoleHelper.PrintSection("🎉 จบ Lesson 08 — สรุป LINQ");
        ConsoleHelper.PrintNote("Where → กรอง | Select → แปลง | OrderBy → เรียง");
        ConsoleHelper.PrintNote("GroupBy → จัดกลุ่ม | First/Any/All → ตรวจสอบ");
        ConsoleHelper.PrintNote("Sum/Avg/Min/Max → คำนวณ | Take/Skip → แบ่งหน้า");
        ConsoleHelper.PrintNote("LINQ เป็น Deferred — execute เมื่อ enumerate เท่านั้น!");
        ConsoleHelper.PrintNote("ฝึกใช้ LINQ ทดแทน manual loop ให้ได้ — code สั้น อ่านง่ายกว่า!");
    }
}
