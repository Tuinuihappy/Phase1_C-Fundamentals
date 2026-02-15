using System.Collections.Immutable;
using CSharpFundamentals.Helpers;

namespace CSharpFundamentals.Lessons;

/// <summary>
/// 📘 Lesson 05: Collections
/// เรียนรู้ Collection types หลักๆ ใน C# — List, Dictionary, Queue, Stack, HashSet
/// </summary>
public static class Lesson05_Collections
{
    public static void Run()
    {
        ConsoleHelper.PrintTitle("Lesson 05: Collections");

        // ─────────────────────────────────────────────────
        //  1. Array — รู้จำนวนสมาชิกล่วงหน้า
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("1. Array (ขนาดคงที่)");

        int[] scores = { 95, 87, 72, 64, 88 };

        ConsoleHelper.PrintCode("ประกาศ Array", "int[] scores = { 95, 87, 72, 64, 88 };");
        ConsoleHelper.PrintResult("Length", scores.Length);
        ConsoleHelper.PrintResult("scores[0]", scores[0]);
        ConsoleHelper.PrintResult("scores[^1] (ตัวสุดท้าย)", scores[^1]);

        // Range operator
        int[] middle = scores[1..4];  // index 1, 2, 3
        ConsoleHelper.PrintCode("Range [1..4]", "int[] middle = scores[1..4]; // ได้ index 1,2,3");
        ConsoleHelper.PrintResult("middle", string.Join(", ", middle));

        ConsoleHelper.PrintNote("Array: ขนาดคงที่, เข้าถึงเร็ว O(1), เหมาะกับข้อมูลที่ไม่เปลี่ยนขนาด");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  2. List<T> — ใช้บ่อยที่สุด!
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("2. List<T> (ขนาดยืดหยุ่น — ใช้บ่อยสุด!)");

        var products = new List<string> { "กาแฟ", "ชาเขียว", "โกโก้" };

        ConsoleHelper.PrintCode("สร้าง List", "var products = new List<string> { \"กาแฟ\", \"ชาเขียว\", \"โกโก้\" };");

        // เพิ่มสมาชิก
        products.Add("นมสด");
        products.AddRange(new[] { "น้ำส้ม", "สมูทตี้" });
        ConsoleHelper.PrintCode("Add / AddRange", "products.Add(\"นมสด\"); products.AddRange(new[] { ... });");

        foreach (var p in products)
            ConsoleHelper.PrintResult("  ", $"🥤 {p}");

        // ค้นหา
        ConsoleHelper.PrintResult("Contains(\"กาแฟ\")", products.Contains("กาแฟ"));
        ConsoleHelper.PrintResult("IndexOf(\"โกโก้\")", products.IndexOf("โกโก้"));
        ConsoleHelper.PrintResult("Find(p => p.Contains(\"ส้ม\"))", products.Find(p => p.Contains("ส้ม")));

        // ลบ
        products.Remove("โกโก้");
        ConsoleHelper.PrintCode("Remove", "products.Remove(\"โกโก้\");");
        ConsoleHelper.PrintResult("Count หลัง Remove", products.Count);

        // Sort
        products.Sort();
        ConsoleHelper.PrintCode("Sort", "products.Sort(); // เรียงลำดับ");
        ConsoleHelper.PrintResult("Sorted", string.Join(", ", products));

        ConsoleHelper.PrintNote("List<T>: เพิ่ม/ลบได้, ใช้ generics, เหมาะกับงานทั่วไป");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  3. Dictionary<K,V> — Key-Value Pairs
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("3. Dictionary<K,V> (Key-Value)");

        var menu = new Dictionary<string, decimal>
        {
            ["ลาเต้"] = 75.00m,
            ["อเมริกาโน่"] = 55.00m,
            ["คาปูชิโน่"] = 80.00m,
            ["มอคค่า"] = 85.00m,
        };

        ConsoleHelper.PrintCode("สร้าง Dictionary", "var menu = new Dictionary<string, decimal> { [\"ลาเต้\"] = 75.00m };");

        foreach (var item in menu)
            ConsoleHelper.PrintResult($"  {item.Key}", $"฿{item.Value:N2}");

        // เพิ่ม/แก้ไข
        menu["ชาเย็น"] = 45.00m;            // เพิ่มใหม่
        menu["ลาเต้"] = 80.00m;              // แก้ไข

        // TryGetValue — ปลอดภัยกว่า []
        ConsoleHelper.PrintCode("TryGetValue", "menu.TryGetValue(\"ลาเต้\", out decimal price)");
        if (menu.TryGetValue("ลาเต้", out decimal lattePrice))
            ConsoleHelper.PrintResult("ลาเต้ (ราคาใหม่)", $"฿{lattePrice:N2}");

        if (!menu.TryGetValue("เอสเพรสโซ่", out _))
            ConsoleHelper.PrintWarning("ไม่มี 'เอสเพรสโซ่' ใน menu");

        ConsoleHelper.PrintResult("ContainsKey(\"ชาเย็น\")", menu.ContainsKey("ชาเย็น"));
        ConsoleHelper.PrintResult("Count", menu.Count);
        ConsoleHelper.PrintNote("Dictionary: ค้นหาเร็ว O(1), Key ห้ามซ้ำ, ใช้ TryGetValue แทน []");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  4. Queue<T> — เข้าก่อนออกก่อน (FIFO)
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("4. Queue<T> — FIFO (เข้าก่อนออกก่อน)");

        var orderQueue = new Queue<string>();
        orderQueue.Enqueue("🧾 Order #001 — ลาเต้เย็น");
        orderQueue.Enqueue("🧾 Order #002 — อเมริกาโน่ร้อน");
        orderQueue.Enqueue("🧾 Order #003 — คาปูชิโน่");

        ConsoleHelper.PrintCode("Enqueue", "orderQueue.Enqueue(\"Order #001\");");
        ConsoleHelper.PrintResult("จำนวนใน Queue", orderQueue.Count);

        // Peek — ดูตัวแรกโดยไม่เอาออก
        ConsoleHelper.PrintResult("Peek (ดูตัวแรก)", orderQueue.Peek());

        // Dequeue — เอาตัวแรกออก
        ConsoleHelper.PrintCode("Dequeue", "กำลังเสิร์ฟ...");
        while (orderQueue.Count > 0)
        {
            string order = orderQueue.Dequeue();
            ConsoleHelper.PrintSuccess($"เสิร์ฟแล้ว: {order}");
        }

        ConsoleHelper.PrintNote("Queue: ใช้กับ task processing, message queue, BFS algorithm");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  5. Stack<T> — เข้าหลังออกก่อน (LIFO)
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("5. Stack<T> — LIFO (เข้าหลังออกก่อน)");

        var undoStack = new Stack<string>();
        undoStack.Push("พิมพ์ 'Hello'");
        undoStack.Push("เพิ่ม Bold");
        undoStack.Push("เปลี่ยนสี");
        undoStack.Push("เพิ่มรูปภาพ");

        ConsoleHelper.PrintCode("Push", "undoStack.Push(\"action\");");
        ConsoleHelper.PrintResult("จำนวนใน Stack", undoStack.Count);

        ConsoleHelper.PrintCode("Undo (Pop)", "กด Ctrl+Z...");
        while (undoStack.Count > 0)
        {
            string action = undoStack.Pop();
            ConsoleHelper.PrintResult("  Undo", $"↩️ ยกเลิก: {action}");
        }

        ConsoleHelper.PrintNote("Stack: ใช้กับ Undo/Redo, expression evaluation, DFS algorithm");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  6. HashSet<T> — ไม่ซ้ำกัน
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("6. HashSet<T> (ไม่มีค่าซ้ำ)");

        var tags = new HashSet<string> { "C#", ".NET", "Backend", "API" };

        ConsoleHelper.PrintCode("สร้าง HashSet", "var tags = new HashSet<string> { \"C#\", \".NET\", \"Backend\", \"API\" };");

        // Add — ถ้าซ้ำจะ return false
        bool added1 = tags.Add("Docker");
        bool added2 = tags.Add("C#");      // ซ้ำ!

        ConsoleHelper.PrintResult("Add(\"Docker\")", $"{added1} (เพิ่มสำเร็จ)");
        ConsoleHelper.PrintResult("Add(\"C#\")", $"{added2} (ซ้ำ — ไม่เพิ่ม!)");

        // Set Operations
        var moreTags = new HashSet<string> { "C#", "Microservices", "Docker", "Azure" };

        var intersection = new HashSet<string>(tags);
        intersection.IntersectWith(moreTags);

        var union = new HashSet<string>(tags);
        union.UnionWith(moreTags);

        ConsoleHelper.PrintCode("IntersectWith", "สิ่งที่ซ้ำกัน (AND)");
        ConsoleHelper.PrintResult("Intersection", string.Join(", ", intersection));

        ConsoleHelper.PrintCode("UnionWith", "รวมทั้งหมด (OR)");
        ConsoleHelper.PrintResult("Union", string.Join(", ", union));

        ConsoleHelper.PrintNote("HashSet: ไม่ซ้ำ, ค้นหาเร็ว O(1), เหมาะกับ tags, unique IDs");
        ConsoleHelper.Pause();

        // ─────────────────────────────────────────────────
        //  7. ImmutableList — เปลี่ยนค่าไม่ได้
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("7. Immutable Collections");

        var immutableList = ImmutableList.Create("A", "B", "C");
        var newList = immutableList.Add("D");  // สร้าง list ใหม่

        ConsoleHelper.PrintCode("ImmutableList", "var newList = immutableList.Add(\"D\"); // สร้างใหม่ ไม่แก้ตัวเดิม");
        ConsoleHelper.PrintResult("immutableList", string.Join(", ", immutableList));
        ConsoleHelper.PrintResult("newList", string.Join(", ", newList));
        ConsoleHelper.PrintNote("ImmutableCollections: Thread-safe, functional programming style");

        // ─────────────────────────────────────────────────
        //  8. สรุป — เลือก Collection ไหนดี?
        // ─────────────────────────────────────────────────
        ConsoleHelper.PrintSection("🎉 จบ Lesson 05 — เลือก Collection ไหนดี?");
        ConsoleHelper.PrintNote("List<T>    → งานทั่วไป, เรียงลำดับ, ค้นหา");
        ConsoleHelper.PrintNote("Dictionary → Key-Value, ค้นหาเร็ว, config/cache");
        ConsoleHelper.PrintNote("Queue      → FIFO, task queue, message processing");
        ConsoleHelper.PrintNote("Stack      → LIFO, undo/redo, expression parsing");
        ConsoleHelper.PrintNote("HashSet    → ค่าไม่ซ้ำ, set operations, tags/unique IDs");
        ConsoleHelper.PrintNote("Immutable  → Thread-safe, functional, state management");
    }
}
