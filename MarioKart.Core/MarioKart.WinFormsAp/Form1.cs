using System;
using System.Drawing;
using System.Windows.Forms;
using MarioKart.Core;
using BusinessLogic;

namespace MarioKart.WinFormsApp
{
    /// <summary>
    /// Предоставляет главное окно для просмотра и управления гонщиками.
    /// </summary>
    public partial class Form1 : Form
    {
      
        private readonly ILogic _logic;

        private ListBox listBoxRacers = null!;
        private Button btnRefresh = null!;
        private Button btnAdd = null!;
        private Button btnEdit = null!;
        private Button btnDelete = null!;
        private Button btnFastest = null!;
        private Button btnGroupByWeight = null!;

        public Form1(ILogic logic)
        {
            _logic = logic;
            InitializeInterface();
            RefreshList();
        }

        private void InitializeInterface()
        {
            this.Text = "Mario Kart Manager (Лабораторная 3)";
            this.Size = new Size(680, 420);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Список гонщиков
            listBoxRacers = new ListBox
            {
                Location = new Point(15, 15),
                Size = new Size(450, 340),
                Font = new Font("Segoe UI", 9.5f)
            };
            this.Controls.Add(listBoxRacers);

            // Кнопка: Обновить
            btnRefresh = new Button { Text = "Обновить", Location = new Point(480, 15), Size = new Size(170, 35) };
            btnRefresh.Click += (s, e) => RefreshList();
            this.Controls.Add(btnRefresh);

            // Кнопка: Добавить
            btnAdd = new Button { Text = "Добавить гонщика...", Location = new Point(480, 60), Size = new Size(170, 35) };
            btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(btnAdd);

            // Кнопка: Редактировать
            btnEdit = new Button { Text = "Редактировать...", Location = new Point(480, 105), Size = new Size(170, 35) };
            btnEdit.Click += BtnEdit_Click;
            this.Controls.Add(btnEdit);

            // Кнопка: Удалить
            btnDelete = new Button { Text = "Удалить выбранного", Location = new Point(480, 150), Size = new Size(170, 35) };
            btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(btnDelete);

            // Бизнес-функция 1: Самый быстрый
            btnFastest = new Button { Text = "Самый быстрый", Location = new Point(480, 210), Size = new Size(170, 35) };
            btnFastest.Click += BtnFastest_Click;
            this.Controls.Add(btnFastest);

            // Бизнес-функция 2: Группировка по весу
            btnGroupByWeight = new Button { Text = "Группировка по весу", Location = new Point(480, 255), Size = new Size(170, 35) };
            btnGroupByWeight.Click += BtnGroupByWeight_Click;
            this.Controls.Add(btnGroupByWeight);
        }

        private void RefreshList()
        {
            listBoxRacers.Items.Clear();
            foreach (var racer in _logic.GetAll())
            {
                listBoxRacers.Items.Add(racer);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            // Открываем второе окно (многооконность)
            using (var form = new RacerEditForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _logic.Create(form.RacerName, form.Kart, form.Speed, form.WeightClass);
                        RefreshList();
                    }
                    catch (ArgumentException ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (listBoxRacers.SelectedItem is Racer selected)
            {
                using (var form = new RacerEditForm(selected))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            if (!_logic.Update(selected.Id, form.RacerName, form.Kart, form.Speed, form.WeightClass))
                                MessageBox.Show("Гонщик не найден.");
                            RefreshList();
                        }
                        catch (ArgumentException ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите гонщика из списка для редактирования!");
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (listBoxRacers.SelectedItem is Racer selected)
            {
                if (!_logic.Delete(selected.Id))
                    MessageBox.Show("Гонщик не найден.");
                RefreshList();
            }
            else
            {
                MessageBox.Show("Сначала выберите гонщика из списка!");
            }
        }

        private void BtnFastest_Click(object? sender, EventArgs e)
        {
            var fastest = _logic.GetFastestRacer();
            if (fastest != null)
            {
                MessageBox.Show($"Самый быстрый гонщик: {fastest.Name}\nСкорость: {fastest.Speed}\nКарт: {fastest.Kart}", "Лидер");
            }
            else
            {
                MessageBox.Show("Список пуст.");
            }
        }

        private void BtnGroupByWeight_Click(object? sender, EventArgs e)
        {
            var groups = _logic.GroupByWeightClass();
            string message = "";
            foreach (var g in groups)
            {
                message += $"Категория [{g.Key}]:\n";
                foreach (var r in g.Value)
                {
                    message += $"  • {r.Name} (Скорость: {r.Speed})\n";
                }
                message += "\n";
            }
            MessageBox.Show(message, "Группировка по категориям веса");
        }
    }
}
