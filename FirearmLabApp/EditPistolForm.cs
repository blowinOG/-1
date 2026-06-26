using System;
using System.Windows.Forms;

namespace FirearmLabApp
{
    public partial class EditPistolForm : Form
    {
        private readonly Pistol _pistol;
        private readonly AppDbContext _context;

        private TextBox txtTitle = null!;
        private TextBox txtCaliber = null!;
        private TextBox txtAmmoType = null!;
        private NumericUpDown numMagazineCapacity = null!;
        private NumericUpDown numCurrentAmmo = null!;
        private NumericUpDown numShotDuration = null!;
        private NumericUpDown numReloadDuration = null!;
        private ComboBox comboShotType = null!;
        private ComboBox comboGrip = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        public EditPistolForm(Pistol pistol, AppDbContext context)
        {
            _pistol = pistol;
            _context = context;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            Text = "Редактирование пистолета";
            ClientSize = new Size(500, 500);
            StartPosition = FormStartPosition.CenterParent;

            AddLabel("Название:", 12, 18);
            txtTitle = AddTextBox(180, 15, 220);

            AddLabel("Калибр:", 12, 58);
            txtCaliber = AddTextBox(180, 55, 220);

            AddLabel("Вместимость магазина:", 12, 98);
            numMagazineCapacity = AddNumber(180, 95, 1, 250, 8, 0);

            AddLabel("Патронов сейчас:", 12, 138);
            numCurrentAmmo = AddNumber(180, 135, 0, 250, 8, 0);

            AddLabel("Тип патрона:", 12, 178);
            txtAmmoType = AddTextBox(180, 175, 220);

            AddLabel("Длительность выстрела:", 12, 218);
            numShotDuration = AddDecimalNumber(180, 215, 0.01M, 30M, 0.25M, 2);
            numShotDuration.Increment = 0.05M;

            AddLabel("Длительность перезарядки:", 12, 258);
            numReloadDuration = AddDecimalNumber(180, 255, 0.01M, 30M, 2.10M, 2);
            numReloadDuration.Increment = 0.05M;

            AddLabel("Тип выстрела:", 12, 298);
            comboShotType = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(180, 295),
                Size = new Size(220, 28)
            };
            comboShotType.Items.AddRange(new object[] { "Боевой", "Холостой" });
            Controls.Add(comboShotType);

            AddLabel("Позиция хвата:", 12, 338);
            comboGrip = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(180, 335),
                Size = new Size(220, 28)
            };
            comboGrip.Items.AddRange(new object[] { "Стандартный хват", "Двуручный хват", "Спортивный хват" });
            Controls.Add(comboGrip);

            btnSave = new Button
            {
                Text = "Сохранить",
                Location = new Point(180, 385),
                Size = new Size(105, 30)
            };
            btnSave.Click += btnSave_Click;
            Controls.Add(btnSave);

            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(295, 385),
                Size = new Size(105, 30)
            };
            btnCancel.Click += (s, e) => Close();
            Controls.Add(btnCancel);
        }

        private void LoadData()
        {
            txtTitle.Text = _pistol.Title;
            txtCaliber.Text = _pistol.Caliber;
            numMagazineCapacity.Value = _pistol.MagazineCapacity;
            numCurrentAmmo.Value = Math.Min(Math.Max((decimal)_pistol.CurrentAmmo, numCurrentAmmo.Minimum), numCurrentAmmo.Maximum);
            txtAmmoType.Text = _pistol.AmmoType;
            numShotDuration.Value = (decimal)_pistol.ShotDurationSimulation;
            numReloadDuration.Value = (decimal)_pistol.ReloadDurationSimulation;
            comboShotType.SelectedItem = _pistol.ShotType;
            comboGrip.SelectedItem = _pistol.GripPosition;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                _pistol.Title = txtTitle.Text;
                _pistol.Caliber = txtCaliber.Text;
                _pistol.MagazineCapacity = (int)numMagazineCapacity.Value;
                _pistol.CurrentAmmo = (int)numCurrentAmmo.Value;
                _pistol.AmmoType = txtAmmoType.Text;
                _pistol.ShotDurationSimulation = (double)numShotDuration.Value;
                _pistol.ReloadDurationSimulation = (double)numReloadDuration.Value;
                _pistol.ShotType = comboShotType.SelectedItem?.ToString() ?? "Боевой";
                _pistol.GripPosition = comboGrip.SelectedItem?.ToString() ?? "Стандартный хват";

                _context.SaveChanges();
                MessageBox.Show("Изменения сохранены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label { Text = text, Location = new Point(x, y), Size = new Size(165, 25) });
        }

        private TextBox AddTextBox(int x, int y, int width)
        {
            var textBox = new TextBox { Location = new Point(x, y), Size = new Size(width, 27) };
            Controls.Add(textBox);
            return textBox;
        }

        private NumericUpDown AddNumber(int x, int y, int min, int max, int value, int decimalPlaces)
        {
            return AddDecimalNumber(x, y, min, max, value, decimalPlaces);
        }

        private NumericUpDown AddDecimalNumber(int x, int y, decimal min, decimal max, decimal value, int decimalPlaces)
        {
            var number = new NumericUpDown
            {
                Location = new Point(x, y),
                Size = new Size(220, 27),
                Minimum = min,
                Maximum = max,
                DecimalPlaces = decimalPlaces,
                Value = value
            };
            Controls.Add(number);
            return number;
        }
    }
}
