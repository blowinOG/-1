using System;
using System.Windows.Forms;

namespace FirearmLabApp
{
    public partial class AssaultRifleForm : Form
    {
        private AssaultRifle _rifle;
        private AppDbContext _context;

        private Label lblInfo = null!;
        private ComboBox comboFireMode = null!;
        private ComboBox comboMagazineType = null!;
        private Button btnApplyMode = null!;
        private Button btnShoot = null!;
        private Button btnReload = null!;
        private Button btnAttachBayonet = null!;
        private Button btnDetachStock = null!;
        private Button btnGetDescription = null!;
        private Button btnGetDetails = null!;

        public AssaultRifleForm(AssaultRifle rifle)
        {
            _rifle = rifle;
            _context = new AppDbContext();
            InitializeComponent();
            LoadFromDatabase();
            UpdateUI();
        }

        private void InitializeComponent()
        {
            lblInfo = new Label();
            comboFireMode = new ComboBox();
            comboMagazineType = new ComboBox();
            btnApplyMode = new Button();
            btnShoot = new Button();
            btnReload = new Button();
            btnAttachBayonet = new Button();
            btnDetachStock = new Button();
            btnGetDescription = new Button();
            btnGetDetails = new Button();
            SuspendLayout();

            lblInfo.BorderStyle = BorderStyle.FixedSingle;
            lblInfo.Location = new Point(12, 12);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(520, 230);
            lblInfo.TabIndex = 0;

            comboFireMode.DropDownStyle = ComboBoxStyle.DropDownList;
            comboFireMode.Items.AddRange(new object[] { "Одиночный", "Очередь" });
            comboFireMode.Location = new Point(12, 255);
            comboFireMode.Name = "comboFireMode";
            comboFireMode.Size = new Size(160, 28);
            comboFireMode.TabIndex = 1;

            comboMagazineType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboMagazineType.Items.AddRange(new object[] { "Обычный магазин", "Увеличенный магазин" });
            comboMagazineType.Location = new Point(180, 255);
            comboMagazineType.Name = "comboMagazineType";
            comboMagazineType.Size = new Size(180, 28);
            comboMagazineType.TabIndex = 2;

            btnApplyMode.Location = new Point(370, 250);
            btnApplyMode.Name = "btnApplyMode";
            btnApplyMode.Size = new Size(160, 35);
            btnApplyMode.TabIndex = 3;
            btnApplyMode.Text = "Применить режим";
            btnApplyMode.Click += btnApplyMode_Click;

            btnShoot.Location = new Point(12, 300);
            btnShoot.Name = "btnShoot";
            btnShoot.Size = new Size(160, 40);
            btnShoot.TabIndex = 4;
            btnShoot.Text = "Выстрелить";
            btnShoot.Click += btnShoot_Click;

            btnReload.Location = new Point(180, 300);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(160, 40);
            btnReload.TabIndex = 5;
            btnReload.Text = "Перезарядить";
            btnReload.Click += btnReload_Click;

            btnAttachBayonet.Location = new Point(348, 300);
            btnAttachBayonet.Name = "btnAttachBayonet";
            btnAttachBayonet.Size = new Size(182, 40);
            btnAttachBayonet.TabIndex = 6;
            btnAttachBayonet.Text = "Примкнуть штык-нож";
            btnAttachBayonet.Click += btnAttachBayonet_Click;

            btnDetachStock.Location = new Point(12, 350);
            btnDetachStock.Name = "btnDetachStock";
            btnDetachStock.Size = new Size(160, 40);
            btnDetachStock.TabIndex = 7;
            btnDetachStock.Text = "Отсоединить приклад";
            btnDetachStock.Click += btnDetachStock_Click;

            btnGetDescription.Location = new Point(180, 350);
            btnGetDescription.Name = "btnGetDescription";
            btnGetDescription.Size = new Size(160, 40);
            btnGetDescription.TabIndex = 8;
            btnGetDescription.Text = "Описание";
            btnGetDescription.Click += btnGetDescription_Click;

            btnGetDetails.Location = new Point(348, 350);
            btnGetDetails.Name = "btnGetDetails";
            btnGetDetails.Size = new Size(182, 40);
            btnGetDetails.TabIndex = 9;
            btnGetDetails.Text = "Детали ООП";
            btnGetDetails.Click += btnGetDetails_Click;

            ClientSize = new Size(544, 410);
            Controls.Add(lblInfo);
            Controls.Add(comboFireMode);
            Controls.Add(comboMagazineType);
            Controls.Add(btnApplyMode);
            Controls.Add(btnShoot);
            Controls.Add(btnReload);
            Controls.Add(btnAttachBayonet);
            Controls.Add(btnDetachStock);
            Controls.Add(btnGetDescription);
            Controls.Add(btnGetDetails);
            Name = "AssaultRifleForm";
            Text = "Штурмовая винтовка";
            FormClosing += OnFormClosing;
            ResumeLayout(false);
        }

        private void LoadFromDatabase()
        {
            var dbRifle = _context.AssaultRifles.Find(_rifle.Id);
            if (dbRifle == null)
                return;

            _rifle.Title = dbRifle.Title;
            _rifle.Caliber = dbRifle.Caliber;
            _rifle.MagazineCapacity = dbRifle.MagazineCapacity;
            _rifle.CurrentAmmo = dbRifle.CurrentAmmo;
            _rifle.EffectiveRange = dbRifle.EffectiveRange;
            _rifle.AllowedAttachments = dbRifle.AllowedAttachments;
            _rifle.FireMode = dbRifle.FireMode;
            _rifle.MagazineType = dbRifle.MagazineType;
            _rifle.BayonetAttached = dbRifle.BayonetAttached;
            _rifle.StockDetached = dbRifle.StockDetached;
        }

        private void SaveToDatabase()
        {
            var dbRifle = _context.AssaultRifles.Find(_rifle.Id);
            if (dbRifle == null)
                return;

            dbRifle.CurrentAmmo = _rifle.CurrentAmmo;
            dbRifle.FireMode = _rifle.FireMode;
            dbRifle.MagazineType = _rifle.MagazineType;
            dbRifle.BayonetAttached = _rifle.BayonetAttached;
            dbRifle.StockDetached = _rifle.StockDetached;
            _context.SaveChanges();
        }

        private void UpdateUI()
        {
            lblInfo.Text = _rifle.GetInfo();
            comboFireMode.SelectedItem = _rifle.FireMode;
            comboMagazineType.SelectedItem = _rifle.MagazineType;
        }

        private void btnApplyMode_Click(object? sender, EventArgs e)
        {
            try
            {
                _rifle.FireMode = comboFireMode.SelectedItem?.ToString() ?? "Одиночный";
                _rifle.MagazineType = comboMagazineType.SelectedItem?.ToString() ?? "Обычный магазин";
                SaveToDatabase();
                UpdateUI();
                MessageBox.Show("Режим выстрела и тип магазина обновлены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShoot_Click(object? sender, EventArgs e)
        {
            string result = _rifle.Shoot();
            SaveToDatabase();
            UpdateUI();
            MessageBox.Show(result, "Выстрел", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnReload_Click(object? sender, EventArgs e)
        {
            string result = _rifle.Reload();
            SaveToDatabase();
            UpdateUI();
            MessageBox.Show(result, "Перезарядка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAttachBayonet_Click(object? sender, EventArgs e)
        {
            string result = _rifle.AttachBayonet();
            SaveToDatabase();
            UpdateUI();
            MessageBox.Show(result, "Собственная функция", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDetachStock_Click(object? sender, EventArgs e)
        {
            string result = _rifle.DetachStock();
            SaveToDatabase();
            UpdateUI();
            MessageBox.Show(result, "Собственная функция", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnGetDescription_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(_rifle.GetDescription(), "Описание", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnGetDetails_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(_rifle.GetDetails(), "Детали ООП", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OnFormClosing(object? sender, FormClosingEventArgs e)
        {
            SaveToDatabase();
            _context.Dispose();
        }
    }
}
