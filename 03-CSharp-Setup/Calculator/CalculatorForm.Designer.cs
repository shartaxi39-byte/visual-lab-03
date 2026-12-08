#nullable enable

partial class CalculatorForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label firstLabel = null!;
    private Label secondLabel = null!;
    private TextBox a = null!;
    private TextBox b = null!;
    private Button addButton = null!;
    private Button subtractButton = null!;
    private Button multiplyButton = null!;
    private Button divideButton = null!;
    private Label result = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        
        SuspendLayout();
        firstLabel = new Label();
        firstLabel.Name = "firstLabel";
        firstLabel.Location = new Point(22, 28);
        firstLabel.Size = new Size(178, 25);
        firstLabel.Text = "Эхний тоо";
        
        secondLabel = new Label();
        secondLabel.Name = "secondLabel";
        secondLabel.Location = new Point(221, 28);
        secondLabel.Size = new Size(178, 25);
        secondLabel.Text = "Хоёр дахь тоо";
        
        a = new TextBox();
        a.Name = "a";
        a.Location = new Point(22, 57);
        a.Size = new Size(178, 28);
        
        a.AccessibleName = "Эхний тоо";
        a.TabIndex = 0;
        b = new TextBox();
        b.Name = "b";
        b.Location = new Point(221, 57);
        b.Size = new Size(178, 28);
        
        b.AccessibleName = "Хоёр дахь тоо";
        b.TabIndex = 1;
        addButton = new Button();
        addButton.Name = "addButton";
        addButton.Location = new Point(22, 104);
        addButton.Size = new Size(85, 38);
        addButton.Text = "+";
        addButton.AccessibleName = "Нэмэх";
        addButton.TabIndex = 2;
        addButton.Click += AddClick;
        subtractButton = new Button();
        subtractButton.Name = "subtractButton";
        subtractButton.Location = new Point(119, 104);
        subtractButton.Size = new Size(85, 38);
        subtractButton.Text = "−";
        subtractButton.AccessibleName = "Хасах";
        subtractButton.TabIndex = 3;
        subtractButton.Click += SubtractClick;
        multiplyButton = new Button();
        multiplyButton.Name = "multiplyButton";
        multiplyButton.Location = new Point(216, 104);
        multiplyButton.Size = new Size(85, 38);
        multiplyButton.Text = "×";
        multiplyButton.AccessibleName = "Үржих";
        multiplyButton.TabIndex = 4;
        multiplyButton.Click += MultiplyClick;
        divideButton = new Button();
        divideButton.Name = "divideButton";
        divideButton.Location = new Point(313, 104);
        divideButton.Size = new Size(85, 38);
        divideButton.Text = "÷";
        divideButton.AccessibleName = "Хуваах";
        divideButton.TabIndex = 5;
        divideButton.Click += DivideClick;
        result = new Label();
        result.Name = "result";
        result.Location = new Point(22, 164);
        result.Size = new Size(370, 40);
        result.Text = "Үр дүн: —";
        result.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        result.TextAlign = ContentAlignment.MiddleLeft;
        AutoScaleMode = AutoScaleMode.Font;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AcceptButton = addButton;
        BackColor = Color.White;
        ClientSize = new Size(420, 230);
        Font = new Font("Segoe UI", 11F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "CalculatorForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Лаб 03 · Дөрвөн үйлдлийн тооны машин";
        Controls.AddRange(new Control[] { firstLabel, secondLabel, a, b, addButton, subtractButton, multiplyButton, divideButton, result });
        ResumeLayout(false);
        PerformLayout();
    }
}