using System;
using System.Windows.Forms;

namespace FirearmLabApp
{
    public partial class PistolForm : Form
    {
        private Pistol _pistol;
        private AppDbContext _context;

        private Label lblInfo = null!;
        private ComboBox comboShotType = null!;
        private ComboBox comboGrip = null!;
        private NumericUpDown numericDistance = null!;
        private NumericUpDown numericAngle = null!;
        private Button btnApplySettings = null!;
        private Button btnShoot = null!;
        private Button btnReload = null!;
        private Button btnChangeGrip = null!;
        private Button btnTrajectory = null!;
        private Button btnGetDescription = null!;
        private Button btnGetDetails = null!;

        public PistolForm(Pistol pistol)
        {
            _pistol = pistol;
            _context = new AppDbContext();
            InitializeComponent();
            LoadFromDatabase();
            UpdateUI();
        }

        private void InitializeComponent()
        {
            lblInfo = new Label();
            comboShotType = new ComboBox();
            comboGrip = new ComboBox();
            numericDistance = new NumericUpDown();
            numericAngle = new NumericUpDown();
            btnApplySettings = new Button();
            btnShoot = new Button();
            btnReload = new Button();
            btnChangeGrip = new Button();
            btnTrajectory = new Button();
            btnGetDescription = new Button();
            btnGetDetails = new Button();
            ((System.ComponentModel.ISupportInitialize)numericDistance).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericAngle).BeginInit();
            SuspendLayout();

            lblInfo.BorderStyle = BorderStyle.FixedSingle;
            lblInfo.Location = new Point(12, 12);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(560, 225);
            lblInfo.TabIndex = 0;

            comboShotType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboShotType.Items.AddRange(new object[] { "Боевой", "Холостой" });
            comboShotType.Location = new Point(12, 250);
            comboShotType.Name = "comboShotType";
            comboShotType.Size = new Size(140, 28);
            comboShotType.TabIndex = 1;

            comboGrip.DropDownStyle = ComboBoxStyle.DropDownList;
            comboGrip.Items.AddRange(new object[] { "Стандартный хват", "Двуручный хват", "Спортивный хват" });
            comboGrip.Location = new Point(160, 250);
            comboGrip.Name = "comboGrip";
            comboGrip.Size = new Size(180, 28);
            comboGrip.TabIndex = 2;

            numericDistance.Location = new Point(350, 250);
            numericDistance.Name = "numericDistance";
            numericDistance.Minimum = 1;
            numericDistance.Maximum = 500;
            numericDistance.Value = 25;
            numericDistance.Size = new Size(100, 27);
            numericDistance.TabIndex = 3;

            numericAngle.DecimalPlaces = 1;
            numericAngle.Location = new Point(460, 250);
            numericAngle.Name = "numericAngle";
            numericAngle.Minimum = -10;
            numericAngle.Maximum = 45;
            numericAngle.Value = 5;
            numericAngle.Size = new Size(112, 27);
            numericAngle.TabIndex = 4;

            btnApplySettings.Location = new Point(12, 292);
            btnApplySettings.Name = "btnApplySettings";
            btnApplySettings.Size = new Size(180, 38);
            btnApplySettings.TabIndex = 5;
            btnApplySettings.Text = "Применить настройки";
            btnApplySettings.Click += btnApplySettings_Click;

            btnShoot.Location = new Point(200, 292);
            btnShoot.Name = "btnShoot";
            btnShoot.Size = new Size(120, 38);
            btnShoot.TabIndex = 6;
            btnShoot.Text = "Выстрелить";
            btnShoot.Click += btnShoot_Click;

            btnReload.Location = new Point(328, 292);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(120, 38);
            btnReload.TabIndex = 7;
            btnReload.Text = "Перезарядить";
            btnReload.Click += btnReload_Click;

            btnChangeGrip.Location = new Point(456, 292);
            btnChangeGrip.Name = "btnChangeGrip";
            btnChangeGrip.Size = new Size(116, 38);
            btnChangeGrip.TabIndex = 8;
            btnChangeGrip.Text = "Сменить хват";
            btnChangeGrip.Click += btnChangeGrip_Click;

            btnTrajectory.Location = new Point(12, 342);
            btnTrajectory.Name = "btnTrajectory";
            btnTrajectory.Size = new Size(180, 38);
            btnTrajectory.TabIndex = 9;
            btnTrajectory.Text = "Расчёт траектории";
            btnTrajectory.Click += btnTrajectory_Click;

            btnGetDescription.Location = new Point(200, 342);
            btnGetDescription.Name = "btnGetDescription";
            btnGetDescription.Size = new Size(180, 38);
            btnGetDescription.TabIndex = 10;
            btnGetDescription.Text = "Описание";
            btnGetDescription.Click += btnGetDescription_Click;

            btnGetDetails.Location = new Point(392, 342);
            btnGetDetails.Name = "btnGetDetails";
            btnGetDetails.Size = new Size(180, 38);
            btnGetDetails.TabIndex = 11;
            btnGetDetails.Text = "Детали ООП";
            btnGetDetails.Click += btnGetDetails_Click;

            ClientSize = new Size(584, 400);
            Controls.Add(lblInfo);
            Controls.Add(comboShotType);
            Controls.Add(comboGrip);
            Controls.Add(numericDistance);
            Controls.Add(numericAngle);
            Controls.Add(btnApplySettings);
            Controls.Add(btnShoot);
            Controls.Add(btnReload);
            Controls.Add(btnChangeGrip);
            Controls.Add(btnTrajectory);
            Controls.Add(btnGetDescription);
            Controls.Add(btnGetDetails);
            Name = "PistolForm";
            Text = "Пистолет";
            FormClosing += OnFormClosing;
            ((System.ComponentModel.ISupportInitialize)numericDistance).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericAngle).EndInit();
            ResumeLayout(false);
        }

        private void LoadFromDatabase()
        {
            var dbPistol = _context.Pistols.Find(_pistol.Id);
            if (dbPistol == null)
                return;

            _pistol.Title = dbPistol.Title;
            _pistol.Caliber = dbPistol.Caliber;
            _pistol.MagazineCapacity = dbPistol.MagazineCapacity;
            _pistol.CurrentAmmo = dbPistol.CurrentAmmo;
            _pistol.AmmoType = dbPistol.AmmoType;
            _pistol.ShotDurationSimulation = dbPistol.ShotDurationSimulation;
            _pistol.ReloadDurationSimulation = dbPistol.ReloadDurationSimulation;
            _pistol.ShotType = dbPistol.ShotType;
            _pistol.GripPosition = dbPistol.GripPosition;
        }

        private void SaveToDatabase()
        {
            var dbPistol = _context.Pistols.Find(_pistol.Id);
            if (dbPistol == null)
                return;

            dbPistol.CurrentAmmo = _pistol.CurrentAmmo;
            dbPistol.ShotType = _pistol.ShotType;
            dbPistol.GripPosition = _pistol.GripPosition;
            _context.SaveChanges();
        }

        private void UpdateUI()
        {
            lblInfo.Text = _pistol.GetInfo() + "\n\nПоле дистанции — метры, поле угла — градусы.";
            comboShotType.SelectedItem = _pistol.ShotType;
            comboGrip.SelectedItem = _pistol.GripPosition;
        }

        private void btnApplySettings_Click(object? sender, EventArgs e)
        {
            try
            {
                _pistol.ShotType = comboShotType.SelectedItem?.ToString() ?? "Боевой";
                _pistol.GripPosition = comboGrip.SelectedItem?.ToString() ?? "Стандартный хват";
                SaveToDatabase();
                UpdateUI();
                MessageBox.Show("Тип выстрела и хват обновлены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShoot_Click(object? sender, EventArgs e)
        {
            string result = _pistol.Shoot();
            SaveToDatabase();
            UpdateUI();
            MessageBox.Show(result, "Выстрел", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnReload_Click(object? sender, EventArgs e)
        {
            string result = _pistol.Reload();
            SaveToDatabase();
            UpdateUI();
            MessageBox.Show(result, "Перезарядка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnChangeGrip_Click(object? sender, EventArgs e)
        {
            string newGrip = comboGrip.SelectedItem?.ToString() ?? "Стандартный хват";
            string result = _pistol.ChangeGripPosition(newGrip);
            SaveToDatabase();
            UpdateUI();
            MessageBox.Show(result, "Собственная функция", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnTrajectory_Click(object? sender, EventArgs e)
        {
            try
            {
                string result = _pistol.CalculateBulletTrajectory((double)numericDistance.Value, (double)numericAngle.Value);
                MessageBox.Show(result, "Расчёт траектории", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGetDescription_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(_pistol.GetDescription(), "Описание", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnGetDetails_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(_pistol.GetDetails(), "Детали ООП", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OnFormClosing(object? sender, FormClosingEventArgs e)
        {
            SaveToDatabase();
            _context.Dispose();
        }
    }
}
