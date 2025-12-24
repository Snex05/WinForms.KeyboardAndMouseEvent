using System.Globalization;

namespace WinForms.KeyboardAndMouseEvent
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
        }

        int step = 10;

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            //lblResult.Text = "you press the button: " + e.KeyCode.ToString();
            //if (e.KeyCode == Keys.Escape)
            //{
            //    Application.Exit();
            //}

            //if (e.Control && e.KeyCode == Keys.S)
            //{
            //    MessageBox.Show("Press confirm to Save","Save");
            //}
            //else if (e.Control && e.KeyCode == Keys.O)
            //{
            //    MessageBox.Show("Press confirm to Open", "Open");
            //}
            //else if (e.Control && e.KeyCode == Keys.Q)
            //{
            //    Application.Exit();
            //}

            if (e.KeyCode == Keys.Up)
                lblResult.Top -= step;
            else if (e.KeyCode == Keys.Down)
                lblResult.Top += step;
            else if (e.KeyCode == Keys.Left)
                lblResult.Left -= step;
            else if (e.KeyCode == Keys.Right)
                lblResult.Left += step;
        }

        private void txtInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.KeyChar = char.ToUpper(e.KeyChar);

            if (txtCode.Text.Length >= 5 && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            // อนุญาตปุ่มควบคุม เช่น Backspace
            if (char.IsControl(e.KeyChar))
                return;

            // ตรวจสอบประเภทของอักขระ (Unicode)
            UnicodeCategory category = char.GetUnicodeCategory(e.KeyChar);

            // อนุญาตตัวอักษร (ไทย + อังกฤษ)
            // และสระ / วรรณยุกต์ไทย
            if (category == UnicodeCategory.UppercaseLetter ||
                category == UnicodeCategory.LowercaseLetter ||
                category == UnicodeCategory.OtherLetter ||
                category == UnicodeCategory.NonSpacingMark)
            {
                return;
            }

            // นอกเหนือจากนี้ไม่อนุญาต
            e.Handled = true;
        }
    }
}
