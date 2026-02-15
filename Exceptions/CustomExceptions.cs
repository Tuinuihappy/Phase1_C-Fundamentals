namespace CSharpFundamentals.Exceptions;

// ═══════════════════════════════════════════════════════════════
//  Custom Exceptions — ตัวอย่าง Exception ที่สร้างเอง
//  ใช้ในบทเรียน Lesson 06 (Error Handling)
// ═══════════════════════════════════════════════════════════════

/// <summary>
/// Exception สำหรับกรณียอดเงินไม่เพียงพอ
/// สาธิตการสร้าง custom exception พร้อม property เพิ่มเติม
/// </summary>
public class InsufficientFundsException : Exception
{
    public decimal CurrentBalance { get; }
    public decimal AttemptedAmount { get; }

    public InsufficientFundsException(decimal currentBalance, decimal attemptedAmount)
        : base($"ยอดเงินไม่เพียงพอ! ยอดคงเหลือ: {currentBalance:C} / พยายามถอน: {attemptedAmount:C}")
    {
        CurrentBalance = currentBalance;
        AttemptedAmount = attemptedAmount;
    }

    public InsufficientFundsException(string message) : base(message) { }

    public InsufficientFundsException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Exception สำหรับกรณีสินค้าไม่ถูกต้อง
/// สาธิตการสร้าง exception ที่มี error code
/// </summary>
public class InvalidProductException : Exception
{
    public string ErrorCode { get; }
    public string ProductId { get; }

    public InvalidProductException(string productId, string errorCode, string message)
        : base(message)
    {
        ProductId = productId;
        ErrorCode = errorCode;
    }

    public InvalidProductException(string message) : base(message)
    {
        ProductId = string.Empty;
        ErrorCode = string.Empty;
    }

    public InvalidProductException(string message, Exception innerException)
        : base(message, innerException)
    {
        ProductId = string.Empty;
        ErrorCode = string.Empty;
    }
}

/// <summary>
/// Exception สำหรับกรณีอายุไม่ถูกต้อง
/// สาธิตการใช้ exception filter (when clause)
/// </summary>
public class InvalidAgeException : Exception
{
    public int Age { get; }

    public InvalidAgeException(int age)
        : base($"อายุไม่ถูกต้อง: {age} ปี (ต้องอยู่ระหว่าง 0-150)")
    {
        Age = age;
    }
}
