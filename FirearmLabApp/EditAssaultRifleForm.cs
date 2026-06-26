using System;
using System.Windows.Forms;

namespace FirearmLabApp
{
    public partial class EditAssaultRifleForm : Form
    {
        private readonly AssaultRifle _rifle;
        private readonly AppDbContext _context;

        private TextBox txtTitle = null!;
        private TextBox txtCaliber = null!;
        private NumericUpDown numMagazineCapacity = null!;
        private NumericUpDown numCurrentAmmo = null!;
        private NumericUpDown numEffectiveRange = null!;
        private NumericUpDown numAllowedAttachments = null!;
        private ComboBox comboFireMode = null!;
        private ComboBox comboMagazineType = null!;
        private CheckBox checkBayonet = null!;
        private CheckBox checkStockDetached = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        public EditAssaultRifleForm(AssaultRifle rifle, AppDbContext context)
        {
            _rifle = rifle;
            _context = context;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            Text = "Редактирование штурмовой винтовки";
            ClientSize = new Size(430, 430);
            StartPosition = FormStartPosition.CenterParent;

            AddLabel("Название:", 12, 18);
            txtTitle = AddTextBox(180, 15, 220);

            AddLabel("Калибр:", 12, 58);
            txtCaliber = AddTextBox(180, 55, 220);

            AddLabel("Вместимость магазина:", 12, 98);
            numMagazineCapacity = AddNumber(180, 95, 1, 250, 30);

            AddLabel("Патронов сейчас:", 12, 138);
            numCurrentAmmo = AddNumber(180, 135, 0, 250, 30);

            AddLabel("Дальность поражения:", 12, 178);
            numEffectiveRange = AddNumber(180, 175, 1, 3000, 500);

            AddLabel("Допустимых обвесов:", 12, 218);
            numAllowedAttachments = AddNumber(180, 215, 0, 20, 4);

            AddLabel("Режим выстрела:", 12, 258);
            comboFireMode = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(180, 255),
                Size = new Size(220, 28)
            };
            comboFireMode.Items.AddRange(new object[] { "Одиночный", "Очередь" });
            Controls.Add(comboFireMode);

            AddLabel("Тип магазина:", 12, 298);
            comboMagazineType = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(180, 295),
                Size = new Size(220, 28)
            };
            comboMagazineType.Items.AddRange(new object[] { "Обычный магазин", "Увеличенный магазин" });
            Controls.Add(comboMagazineType);

            checkBayonet = new CheckBox
            {
                Text = "Штык-нож примкнут",
                Location = new Point(180, 330),
                Size = new Size(220, 25)
            };
            Controls.Add(checkBayonet);

            checkStockDetached = new CheckBox
            {
                Text = "Приклад отсоединён",
                Location = new Point(180, 355),
                Size = new Size(220, 25)
            };
            Controls.Add(checkStockDetached);

            btnSave = new Button
            {
                Text = "Сохранить",
                Location = new Point(180, 390),
                Size = new Size(105, 30)
            };
            btnSave.Click += btnSave_Click;
            Controls.Add(btnSave);

            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(295, 390),
                Size = new Size(105, 30)
            };
            btnCancel.Click += (s, e) => Close();
            Controls.Add(btnCancel);
        }

        private void LoadData()
        {
            txtTitle.Text = _rifle.Title;
            txtCaliber.Text = _rifle.Caliber;
            numMagazineCapacity.Value = _rifle.MagazineCapacity;
            numCurrentAmmo.Value = Math.Min(Math.Max((decimal)_rifle.CurrentAmmo, numCurrentAmmo.Minimum), numCurrentAmmo.Maximum);
            numEffectiveRange.Value = _rifle.EffectiveRange;
            numAllowedAttachments.Value = _rifle.AllowedAttachments;
            comboFireMode.SelectedItem = _rifle.FireMode;
            comboMagazineType.SelectedItem = _rifle.MagazineType;
            checkBayonet.Checked = _rifle.BayonetAttached;
            checkStockDetached.Checked = _rifle.StockDetached;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                _rifle.Title = txtTitle.Text;
                _rifle.Caliber = txtCaliber.Text;
                _rifle.MagazineCapacity = (int)numMagazineCapacity.Value;
                _rifle.CurrentAmmo = (int)numCurrentAmmo.Value;
                _rifle.EffectiveRange = (int)numEffectiveRange.Value;
                _rifle.AllowedAttachments = (int)numAllowedAttachments.Value;
                _rifle.FireMode = comboFireMode.SelectedItem?.ToString() ?? "Одиночный";
                _rifle.MagazineType = comboMagazineType.SelectedItem?.ToString() ?? "Обычный магазин";
                _rifle.BayonetAttached = checkBayonet.Checked;
                _rifle.StockDetached = checkStockDetached.Checked;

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
            Controls.Add(new Label { Text = text, Location = new Point(x, y), Size = new Size(160, 25) });
        }

        private TextBox AddTextBox(int x, int y, int width)
        {
            var textBox = new TextBox { Location = new Point(x, y), Size = new Size(width, 27) };
            Controls.Add(textBox);
            return textBox;
        }

        private NumericUpDown AddNumber(int x, int y, int min, int max, int value)
        {
            var number = new NumericUpDown
            {
                Location = new Point(x, y),
                Size = new Size(220, 27),
                Minimum = min,
                Maximum = max,
                Value = value
            };
            Controls.Add(number);
            return number;
        }
    }
}
