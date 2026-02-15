using CSharpFundamentals.Helpers;

namespace CSharpFundamentals.Lessons;

public static class Lesson07_FileIO
{
    // ใช้ temp directory เพื่อไม่ไปยุ่งกับไฟล์ user
    static readonly string DemoDir = Path.Combine(Path.GetTempPath(), "CSharpFundamentals_Demo");

    public static void Run()
    {
        ConsoleHelper.PrintTitle("Lesson 07: File I/O");

        // สร้าง demo directory
        Directory.CreateDirectory(DemoDir);
        ConsoleHelper.PrintNote($"Demo directory: {DemoDir}");

        // ─── 1. File.WriteAllText / ReadAllText ───
        ConsoleHelper.PrintSection("1. File.WriteAllText / ReadAllText (ง่ายสุด)");

        string filePath = Path.Combine(DemoDir, "hello.txt");
        File.WriteAllText(filePath, "สวัสดีครับ! 🎉\nนี่คือไฟล์ที่สร้างจาก C#\nLine 3");

        ConsoleHelper.PrintCode("WriteAllText", "File.WriteAllText(path, content);");
        ConsoleHelper.PrintSuccess($"สร้างไฟล์: {filePath}");

        string content = File.ReadAllText(filePath);
        ConsoleHelper.PrintCode("ReadAllText", "string content = File.ReadAllText(path);");
        ConsoleHelper.PrintResult("เนื้อหา", content);
        ConsoleHelper.PrintNote("เหมาะกับไฟล์เล็ก — โหลดทั้งไฟล์เข้า memory");
        ConsoleHelper.Pause();

        // ─── 2. ReadAllLines / WriteAllLines ───
        ConsoleHelper.PrintSection("2. ReadAllLines / WriteAllLines (ทำงานเป็นบรรทัด)");

        string[] lines = File.ReadAllLines(filePath);
        ConsoleHelper.PrintCode("ReadAllLines", "string[] lines = File.ReadAllLines(path);");
        for (int i = 0; i < lines.Length; i++)
            ConsoleHelper.PrintResult($"  Line {i}", lines[i]);

        string csvPath = Path.Combine(DemoDir, "products.csv");
        string[] csvLines = {
            "Name,Price,Stock",
            "กาแฟลาเต้,75.00,50",
            "ชาเขียว,55.00,30",
            "โกโก้,65.00,25",
            "นมสด,45.00,40"
        };
        File.WriteAllLines(csvPath, csvLines);
        ConsoleHelper.PrintCode("WriteAllLines", "File.WriteAllLines(path, string[]);");
        ConsoleHelper.PrintSuccess($"สร้าง CSV: {csvPath}");
        ConsoleHelper.Pause();

        // ─── 3. StreamWriter / StreamReader ───
        ConsoleHelper.PrintSection("3. StreamWriter / StreamReader (ไฟล์ใหญ่)");

        string logPath = Path.Combine(DemoDir, "app.log");

        // StreamWriter — เขียนทีละบรรทัด
        using (var writer = new StreamWriter(logPath))
        {
            for (int i = 1; i <= 5; i++)
                writer.WriteLine($"[{DateTime.Now:HH:mm:ss}] Log entry #{i} — เหตุการณ์ที่ {i}");
        }
        ConsoleHelper.PrintCode("StreamWriter", "using (var writer = new StreamWriter(path)) { writer.WriteLine(...); }");
        ConsoleHelper.PrintSuccess($"เขียน log: {logPath}");

        // StreamReader — อ่านทีละบรรทัด
        ConsoleHelper.PrintCode("StreamReader", "while ((line = reader.ReadLine()) != null)");
        using (var reader = new StreamReader(logPath))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
                ConsoleHelper.PrintResult("  ", line);
        }
        ConsoleHelper.PrintNote("using statement ปิดไฟล์อัตโนมัติ — ป้องกัน resource leak!");
        ConsoleHelper.PrintNote("StreamReader/Writer เหมาะกับไฟล์ใหญ่ — ไม่โหลดทั้งหมดเข้า memory");
        ConsoleHelper.Pause();

        // ─── 4. File.AppendAllText — เขียนต่อท้าย ───
        ConsoleHelper.PrintSection("4. File.AppendAllText (เขียนต่อท้าย)");

        File.AppendAllText(logPath, $"[{DateTime.Now:HH:mm:ss}] APPENDED — บรรทัดเพิ่มเติม\n");
        ConsoleHelper.PrintCode("AppendAllText", "File.AppendAllText(path, text);");
        ConsoleHelper.PrintSuccess("เพิ่มบรรทัดต่อท้ายสำเร็จ");
        ConsoleHelper.Pause();

        // ─── 5. Path Helper — จัดการเส้นทางไฟล์ ───
        ConsoleHelper.PrintSection("5. Path Class (จัดการเส้นทางไฟล์)");

        string testPath = "/Users/dev/projects/app/config.json";

        ConsoleHelper.PrintResult("GetFileName", Path.GetFileName(testPath));
        ConsoleHelper.PrintResult("GetFileNameWithoutExtension", Path.GetFileNameWithoutExtension(testPath));
        ConsoleHelper.PrintResult("GetExtension", Path.GetExtension(testPath));
        ConsoleHelper.PrintResult("GetDirectoryName", Path.GetDirectoryName(testPath));
        ConsoleHelper.PrintResult("Combine", Path.Combine("folder", "sub", "file.txt"));
        ConsoleHelper.PrintResult("GetTempPath", Path.GetTempPath());

        ConsoleHelper.PrintNote("ใช้ Path.Combine แทนการต่อ string ด้วย / หรือ \\ เสมอ!");
        ConsoleHelper.Pause();

        // ─── 6. Directory Operations ───
        ConsoleHelper.PrintSection("6. Directory Operations");

        string subDir = Path.Combine(DemoDir, "sub_folder");
        Directory.CreateDirectory(subDir);
        File.WriteAllText(Path.Combine(subDir, "test.txt"), "test");

        ConsoleHelper.PrintResult("Exists", Directory.Exists(subDir));
        ConsoleHelper.PrintCode("GetFiles", "Directory.GetFiles(path)");
        foreach (var file in Directory.GetFiles(DemoDir))
            ConsoleHelper.PrintResult("  📄", Path.GetFileName(file));

        ConsoleHelper.PrintCode("GetDirectories", "Directory.GetDirectories(path)");
        foreach (var dir in Directory.GetDirectories(DemoDir))
            ConsoleHelper.PrintResult("  📁", Path.GetFileName(dir));

        // File Info
        var fileInfo = new FileInfo(filePath);
        ConsoleHelper.PrintCode("FileInfo", "ข้อมูลละเอียดของไฟล์");
        ConsoleHelper.PrintResult("  Size", $"{fileInfo.Length} bytes");
        ConsoleHelper.PrintResult("  Created", fileInfo.CreationTime.ToString("yyyy-MM-dd HH:mm"));
        ConsoleHelper.PrintResult("  Modified", fileInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm"));
        ConsoleHelper.Pause();

        // ─── 7. File.Exists — เช็คก่อนอ่าน ───
        ConsoleHelper.PrintSection("7. File.Exists — Defensive Programming");

        string safePath = Path.Combine(DemoDir, "maybe_exists.txt");
        ConsoleHelper.PrintCode("Pattern", "if (File.Exists(path)) { ... }");

        if (File.Exists(safePath))
            ConsoleHelper.PrintSuccess("ไฟล์มีอยู่");
        else
            ConsoleHelper.PrintWarning($"ไฟล์ไม่มี: {Path.GetFileName(safePath)}");

        // Cleanup
        ConsoleHelper.PrintSection("🎉 จบ Lesson 07 — สรุป");
        ConsoleHelper.PrintNote("File.ReadAllText/WriteAllText → ไฟล์เล็ก, ง่าย");
        ConsoleHelper.PrintNote("StreamReader/Writer → ไฟล์ใหญ่, ทีละบรรทัด");
        ConsoleHelper.PrintNote("Path.Combine → ใช้แทนการต่อ string เสมอ");
        ConsoleHelper.PrintNote("using statement → ปิด resource อัตโนมัติ");
        ConsoleHelper.PrintNote($"🗑️ ลบ demo files ได้ที่: {DemoDir}");
    }
}
