using System.Globalization;

internal partial class CalculatorForm : Form
{
    public CalculatorForm() => InitializeComponent();

    private void AddClick(object? sender, EventArgs e) => Calculate('+');
    private void SubtractClick(object? sender, EventArgs e) => Calculate('-');
    private void MultiplyClick(object? sender, EventArgs e) => Calculate('*');
    private void DivideClick(object? sender, EventArgs e) => Calculate('/');

    internal static string Evaluate(string left, string right, char op)
    {
        var culture = CultureInfo.CurrentCulture;
        if (!decimal.TryParse(left, NumberStyles.Number, culture, out decimal x) ||
            !decimal.TryParse(right, NumberStyles.Number, culture, out decimal y)) return "Зөв тоо оруулна уу.";
        if (op == '/' && y == 0) return "Тэгээр хуваах боломжгүй.";
        try
        {
            decimal value = op switch
            {
                '+' => x + y, '-' => x - y, '*' => x * y, '/' => x / y,
                _ => throw new ArgumentOutOfRangeException(nameof(op))
            };
            return "Үр дүн: " + value.ToString("G29", culture);
        }
        catch (OverflowException) { return "Энэ тооцооны дүн хэт их байна."; }
    }

    private void Calculate(char op) => result.Text = Evaluate(a.Text, b.Text, op);

    internal void Verify()
    {
        a.Text = "7"; b.Text = "5";
        Calculate('+'); Check("Үр дүн: 12");
        Calculate('-'); Check("Үр дүн: 2");
        Calculate('*'); Check("Үр дүн: 35");
        b.Text = "2"; a.Text = "8";
        Calculate('/'); Check("Үр дүн: 4");
        b.Text = "0";
        Calculate('/'); Check("Тэгээр хуваах боломжгүй.");
        b.Text = "abc";
        Calculate('+'); Check("Зөв тоо оруулна уу.");
        a.Text = "7"; b.Text = "5";
        Calculate('+');
    }

    private void Check(string expected)
    {
        if (result.Text != expected) throw new InvalidOperationException("Expected: " + expected);
    }
}