using CSharpFundamentals.Exceptions;
using CSharpFundamentals.Helpers;

namespace CSharpFundamentals.Lessons;

public static class Lesson06_ErrorHandling
{
    public static void Run()
    {
        ConsoleHelper.PrintTitle("Lesson 06: Error Handling");

        // ─── 1. try / catch / finally ───
        ConsoleHelper.PrintSection("1. try / catch / finally");
        ConsoleHelper.PrintCode("โครงสร้างพื้นฐาน", "try { } catch (Exception ex) { } finally { }");

        try
        {
            int[] numbers = { 1, 2, 3 };
            int value = numbers[5];
        }
        catch (IndexOutOfRangeException ex)
        {
            ConsoleHelper.PrintWarning($"IndexOutOfRangeException: {ex.Message}");
        }
        finally
        {
            ConsoleHelper.PrintNote("finally block ทำงานเสมอ — ไม่ว่าจะเกิด error หรือไม่");
        }
        ConsoleHelper.Pause();

        // ─── 2. Multiple Catch Blocks ───
        ConsoleHelper.PrintSection("2. Multiple Catch Blocks (จาก specific → general)");

        string[] inputs = { "123", "abc", null! };
        foreach (var input in inputs)
        {
            try
            {
                ConsoleHelper.PrintResult("  Input", input ?? "null");
                int parsed = int.Parse(input!);
                ConsoleHelper.PrintSuccess($"  แปลงสำเร็จ: {parsed}");
            }
            catch (FormatException) { ConsoleHelper.PrintWarning($"  FormatException: \"{input}\" ไม่ใช่ตัวเลข!"); }
            catch (ArgumentNullException) { ConsoleHelper.PrintWarning("  ArgumentNullException: input เป็น null!"); }
            catch (Exception ex) { ConsoleHelper.PrintWarning($"  Exception: {ex.Message}"); }
        }
        ConsoleHelper.Pause();

        // ─── 3. Exception Filter (when) ───
        ConsoleHelper.PrintSection("3. Exception Filter (when clause — C# 6+)");
        ConsoleHelper.PrintCode("when", "catch (Exception ex) when (condition) { ... }");

        foreach (var testAge in new[] { 25, -5, 200 })
        {
            try { ValidateAge(testAge); ConsoleHelper.PrintSuccess($"  อายุ {testAge} ถูกต้อง"); }
            catch (InvalidAgeException ex) when (ex.Age < 0)
            { ConsoleHelper.PrintWarning($"  อายุติดลบ: {ex.Age}"); }
            catch (InvalidAgeException ex) when (ex.Age > 150)
            { ConsoleHelper.PrintWarning($"  อายุเกิน: {ex.Age}"); }
        }
        ConsoleHelper.PrintNote("when ไม่ unwind stack — debug ง่ายกว่า if ใน catch");
        ConsoleHelper.Pause();

        // ─── 4. Custom Exceptions ───
        ConsoleHelper.PrintSection("4. Custom Exceptions (InsufficientFundsException)");

        var account = new BankAccount("สมชาย", 1000m);
        ConsoleHelper.PrintResult("ยอดเริ่มต้น", $"฿{account.Balance:N2}");

        try
        {
            account.Withdraw(500m);
            ConsoleHelper.PrintSuccess($"ถอน ฿500 → คงเหลือ: ฿{account.Balance:N2}");
            account.Withdraw(800m);
        }
        catch (InsufficientFundsException ex)
        {
            ConsoleHelper.PrintWarning(ex.Message);
            ConsoleHelper.PrintResult("  คงเหลือ", $"฿{ex.CurrentBalance:N2}");
            ConsoleHelper.PrintResult("  พยายามถอน", $"฿{ex.AttemptedAmount:N2}");
        }
        ConsoleHelper.Pause();

        // ─── 5. throw vs throw ex ───
        ConsoleHelper.PrintSection("5. throw & re-throw");
        ConsoleHelper.PrintCode("throw;", "รักษา stack trace | throw ex; รีเซ็ต stack trace");

        try { ProcessOrder("INVALID-001"); }
        catch (InvalidProductException ex)
        {
            ConsoleHelper.PrintWarning($"[{ex.ErrorCode}] {ex.Message}");
            ConsoleHelper.PrintResult("  ProductId", ex.ProductId);
        }
        ConsoleHelper.PrintNote("ใช้ throw; แทน throw ex; เพื่อรักษา original stack trace");
        ConsoleHelper.Pause();

        // ─── 6. Best Practices ───
        ConsoleHelper.PrintSection("🎉 จบ Lesson 06 — Best Practices");
        ConsoleHelper.PrintNote("❌ อย่า catch (Exception) กว้างเกินไป");
        ConsoleHelper.PrintNote("✅ ใช้ TryParse/TryGetValue แทน try/catch เมื่อทำได้");
        ConsoleHelper.PrintNote("✅ สร้าง Custom Exception เมื่อ built-in ไม่สื่อความหมาย");
        ConsoleHelper.PrintNote("✅ ใช้ throw; ไม่ใช่ throw ex; เพื่อรักษา stack trace");
    }

    static void ValidateAge(int age)
    {
        if (age < 0 || age > 150) throw new InvalidAgeException(age);
    }

    static void ProcessOrder(string productId)
    {
        try { ValidateProduct(productId); }
        catch { throw new InvalidProductException(productId, "PROD-404", $"ไม่พบสินค้า '{productId}'"); }
    }

    static void ValidateProduct(string id)
    {
        if (id.StartsWith("INVALID")) throw new Exception($"Product '{id}' ไม่ถูกต้อง");
    }

    class BankAccount(string owner, decimal initialBalance)
    {
        public string Owner => owner;
        public decimal Balance { get; private set; } = initialBalance;
        public void Withdraw(decimal amount)
        {
            if (amount > Balance) throw new InsufficientFundsException(Balance, amount);
            Balance -= amount;
        }
    }
}
