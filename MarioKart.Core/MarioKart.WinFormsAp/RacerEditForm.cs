using System;
using System.Drawing;
using System.Windows.Forms;
using MarioKart.Core;

namespace MarioKart.WinFormsApp
{
    /// <summary>
    /// Предоставляет диалоговое окно для создания и редактирования гонщика.
    /// </summary>
    public class RacerEditForm : Form
    {
        public string RacerName => txtName.Text.Trim();
        public string Kart => txtKart.Text.Trim();
        public int Speed => (int)numSpeed.Value;
        public string WeightClass => cmbWeight.SelectedItem?.ToString() ?? "Medium";

        private TextBox txtName;
        private TextBox txtKart;
        private NumericUpDown numSpeed;
        private ComboBox cmbWeight;
        private Button btnSave;
        private Button btnCancel;

        public RacerEditForm(Racer? existing = null)
        {
            this.Text = existing == null ? "Добавить гонщика" : "Редактировать гонщика";
            this.Size = new Size(320, 260);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Метки и поля ввода
            var lbl1 = new Label { Text = "Имя:", Location = new Point(15, 15), AutoSize = true };
            txtName = new TextBox { Location = new Point(110, 12), Width = 170, Text = existing?.Name ?? "" };

            var lbl2 = new Label { Text = "Карт:", Location = new Point(15, 50), AutoSize = true };
            txtKart = new TextBox { Location = new Point(110, 47), Width = 170, Text = existing?.Kart ?? "" };

            var lbl3 = new Label { Text = "Скорость:", Location = new Point(15, 85), AutoSize = true };
            numSpeed = new NumericUpDown { Location = new Point(110, 82), Width = 170, Minimum = 1, Maximum = 200, Value = existing?.Speed ?? 50 };

            var lbl4 = new Label { Text = "Категория:", Location = new Point(15, 120), AutoSize = true };
            cmbWeight = new ComboBox { Location = new Point(110, 117), Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbWeight.Items.AddRange(new object[] { "Light", "Medium", "Heavy" });
            cmbWeight.SelectedItem = existing?.WeightClass ?? "Medium";

            btnSave = new Button { Text = "Сохранить", Location = new Point(40, 165), Width = 100, DialogResult = DialogResult.OK };
            btnCancel = new Button { Text = "Отмена", Location = new Point(160, 165), Width = 100, DialogResult = DialogResult.Cancel };

            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите имя гонщика!");
                    this.DialogResult = DialogResult.None;
                }
            };

            this.Controls.AddRange(new Control[] { lbl1, txtName, lbl2, txtKart, lbl3, numSpeed, lbl4, cmbWeight, btnSave, btnCancel });
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }
    }
}
