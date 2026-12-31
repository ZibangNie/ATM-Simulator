namespace ATM;

// Kept for compatibility with callers of the original demo.
// Live terminals keep their transaction logs inside the current options form.
public sealed class ClassInFile2
{
    private ClassInFile2() { }
    public static ClassInFile2 SharedInstance { get; } = new();
    public string a = string.Empty;
}
