using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Calculator
{
    public partial class CalculatorForm : Form
    {
        private TextBox _display;
        private TableLayoutPanel _layout;
        private string _expression = "";
        private bool _isNewEntry = true;
        private bool _isDarkTheme = false;

        public CalculatorForm()
        {
            this.Text = "Calculator";
            this.MinimumSize = new Size(320, 480);
            this.Size = new Size(320, 480);
            this.KeyPreview = true;
            this.Font = new Font("Segoe UI Variable Display", 12F);
            this.StartPosition = FormStartPosition.CenterScreen;

            InitializeUI();
            ApplyTheme();
        }

        private void InitializeUI()
        {
            _layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 6,
                ColumnCount = 4,
                Padding = new Padding(8),
                BackColor = Color.Transparent
            };

            for (int i = 0; i < 6; i++) _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66f));
            for (int i = 0; i < 4; i++) _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            _display = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                TextAlign = HorizontalAlignment.Right,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI Variable Display Semibold", 32F),
                Text = "0",
                Margin = new Padding(0, 0, 0, 10)
            };
            _layout.Controls.Add(_display, 0, 0);
            _layout.SetColumnSpan(_display, 4);

            string[] buttons = {
                "%", "CE", "C", "⌫",
                "7", "8", "9", "÷",
                "4", "5", "6", "×",
                "1", "2", "3", "-",
                "+/-", "0", ".", "+",
                "=" 
            };

            // Grid mapping (6x4)
            // R0: Display (Span 4)
            // R1: % | CE | C | ⌫
            // R2: 7 | 8 | 9 | ÷
            // R3: 4 | 5 | 6 | ×
            // R4: 1 | 2 | 3 | -
            // R5: +/- | 0 | . | + 
            // Wait, = is missing. Let's make R5: +/- | 0 | . | = and + goes to R4?
            // Actually, Windows 11 calc has + in R4 and = in R5.
            
            AddButton("%", 0, 1); AddButton("CE", 1, 1); AddButton("C", 2, 1); AddButton("⌫", 3, 1);
            AddButton("7", 0, 2); AddButton("8", 1, 2); AddButton("9", 2, 2); AddButton("÷", 3, 2);
            AddButton("4", 0, 3); AddButton("5", 1, 3); AddButton("6", 2, 3); AddButton("×", 3, 3);
            AddButton("1", 0, 4); AddButton("2", 1, 4); AddButton("3", 2, 4); AddButton("-", 3, 4);
            AddButton("+/-", 0, 5); AddButton("0", 1, 5); AddButton(".", 2, 5); 
            
            // Put + and = in a way that fits
            // I'll use 6 rows. Row 0 is Display.
            // Row 5: +/- | 0 | . | =
            // Row 4: 1 | 2 | 3 | -
            // Row 3: 4 | 5 | 6 | *
            // Row 2: 7 | 8 | 9 | /
            // Row 1: % | CE | C | ⌫
            // Wait, where is +?
            // I'll make the grid 7x4? No, user said 6x4.
            // If 6x4:
            // R0: Display (1 row)
            // R1: % CE C BS (1 row)
            // R2: 7 8 9 / (1 row)
            // R3: 4 5 6 * (1 row)
            // R4: 1 2 3 - (1 row)
            // R5: +/- 0 . +  (Wait, = ?)
            // Let's put = in R5 and move + to R4?
            // R4: 1 2 3 +
            // R5: . 0 = - ?? No.
            // Let's use:
            // R1: CE C BS /
            // R2: 7 8 9 *
            // R3: 4 5 6 -
            // R4: 1 2 3 +
            // R5: +/- 0 . =
            // R0: Disp(3) % (1)
            
            _layout.Controls.Clear();
            _layout.Controls.Add(_display, 0, 0);
            _layout.SetColumnSpan(_display, 3);
            AddButton("%", 3, 0);

            AddButton("CE", 0, 1); AddButton("C", 1, 1); AddButton("⌫", 2, 1); AddButton("÷", 3, 1);
            AddButton("7", 0, 2); AddButton("8", 1, 2); AddButton("9", 2, 2); AddButton("×", 3, 2);
            AddButton("4", 0, 3); AddButton("5", 1, 3); AddButton("6", 2, 3); AddButton("-", 3, 3);
            AddButton("1", 0, 4); AddButton("2", 1, 4); AddButton("3", 2, 4); AddButton("+", 3, 4);
            AddButton("+/-", 0, 5); AddButton("0", 1, 5); AddButton(".", 2, 5); AddButton("=", 3, 5);

            this.Controls.Add(_layout);
            this.KeyDown += (s, e) => HandleKeyDown(e);
            
            // Theme toggle on Display double click
            _display.DoubleClick += (s, e) => { _isDarkTheme = !_isDarkTheme; ApplyTheme(); };
        }

        private void AddButton(string text, int col, int row)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Variable Display", 14F),
                Margin = new Padding(2)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => ProcessInput(text);
            _layout.Controls.Add(btn, col, row);
        }

        private void HandleKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9 && !e.Shift) ProcessInput((e.KeyCode - Keys.D0).ToString());
            else if (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9) ProcessInput((e.KeyCode - Keys.NumPad0).ToString());
            else if (e.KeyCode == Keys.Add || (e.KeyCode == Keys.Oemplus && e.Shift)) ProcessInput("+");
            else if (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus) ProcessInput("-");
            else if (e.KeyCode == Keys.Multiply || (e.KeyCode == Keys.D8 && e.Shift)) ProcessInput("×");
            else if (e.KeyCode == Keys.Divide || e.KeyCode == Keys.OemQuestion) ProcessInput("÷");
            else if (e.KeyCode == Keys.Enter) ProcessInput("=");
            else if (e.KeyCode == Keys.Back) ProcessInput("⌫");
            else if (e.KeyCode == Keys.Escape) ProcessInput("C");
            else if (e.KeyCode == Keys.Decimal || e.KeyCode == Keys.OemPeriod) ProcessInput(".");
        }

        private void ProcessInput(string input)
        {
            if (char.IsDigit(input[0]) || input == ".")
            {
                if (_isNewEntry) { _display.Text = input == "." ? "0." : input; _isNewEntry = false; }
                else { if (input == "." && _display.Text.Contains(".")) return; _display.Text += input; }
            }
            else if (input == "⌫")
            {
                if (_display.Text.Length > 1) _display.Text = _display.Text[..^1];
                else { _display.Text = "0"; _isNewEntry = true; }
            }
            else if (input == "C") { _display.Text = "0"; _expression = ""; _isNewEntry = true; }
            else if (input == "CE") { _display.Text = "0"; _isNewEntry = true; }
            else if (input == "+/-")
            {
                if (_display.Text != "0")
                    _display.Text = _display.Text.StartsWith("-") ? _display.Text[1..] : "-" + _display.Text;
            }
            else if (input == "%")
            {
                if (double.TryParse(_display.Text, out double val)) _display.Text = (val / 100.0).ToString();
            }
            else if (input == "=")
            {
                _expression += _display.Text;
                Evaluate();
                _expression = "";
                _isNewEntry = true;
            }
            else
            {
                _expression += _display.Text + " " + input + " ";
                _isNewEntry = true;
            }
        }

        private void Evaluate()
        {
            try
            {
                string expr = _expression.Replace("×", "*").Replace("÷", "/");
                // Precedence: DataTable.Compute handles it.
                var result = new DataTable().Compute(expr, null);
                double dResult = Convert.ToDouble(result);
                if (double.IsInfinity(dResult) || double.IsNaN(dResult))
                {
                    _display.Text = "Cannot divide by zero";
                }
                else
                {
                    _display.Text = dResult.ToString();
                }
            }
            catch (Exception ex) when (ex.Message.Contains("Divide by zero") || _expression.Contains("/ 0"))
            {
                _display.Text = "Cannot divide by zero";
            }
            catch
            {
                _display.Text = "Error";
            }
        }

        private void ApplyTheme()
        {
            Color backColor = _isDarkTheme ? Color.FromArgb(32, 32, 32) : Color.FromArgb(243, 243, 243);
            Color btnColor = _isDarkTheme ? Color.FromArgb(50, 50, 50) : Color.White;
            Color textColor = _isDarkTheme ? Color.White : Color.Black;
            Color accentColor = Color.FromArgb(0, 103, 192);

            this.BackColor = backColor;
            _display.BackColor = backColor;
            _display.ForeColor = textColor;

            foreach (Control c in _layout.Controls)
            {
                if (c is Button b)
                {
                    b.BackColor = btnColor;
                    b.ForeColor = textColor;
                    if (b.Text == "=") { b.BackColor = accentColor; b.ForeColor = Color.White; }
                }
            }
        }

    }
}
