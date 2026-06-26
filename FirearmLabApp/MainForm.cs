using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace FirearmLabApp
{
    public partial class MainForm : Form
    {
        private ListBox listBoxWeapons = null!;
        private Button btnAdd = null!;
        private Button btnOpen = null!;
        private Button btnDelete = null!;
        private Button btnRefresh = null!;
        private Button btnEdit = null!;
        private Button btnDemoAk = null!;
        private Button btnDemoM4 = null!;
        private Button btnDemoAkCopy = null!;
        private Button btnDemoPistol = null!;

        private AppDbContext _context = null!;
        private List<Weapon> _availableWeapons = new();

        public MainForm()
        {
            InitializeComponent();
            _context = new AppDbContext();

            try
            {
                _context.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось подключиться к PostgreSQL. Проверьте строку подключения в AppDbContext.cs.\n\n" + ex.Message,
                    "Ошибка подключения к базе данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            LoadAvailableWeaponsList();
            LoadWeapons();
        }

        private void InitializeComponent()
        {
            listBoxWeapons = new ListBox();
            btnAdd = new Button();
            btnOpen = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            btnEdit = new Button();
            btnDemoAk = new Button();
            btnDemoM4 = new Button();
            btnDemoAkCopy = new Button();
            btnDemoPistol = new Button();
            SuspendLayout();

            listBoxWeapons.FormattingEnabled = true;
            listBoxWeapons.Location = new Point(12, 12);
            listBoxWeapons.Name = "listBoxWeapons";
            listBoxWeapons.Size = new Size(430, 184);
            listBoxWeapons.TabIndex = 0;

            btnEdit.Location = new Point(12, 220);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(210, 35);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Редактировать";
            btnEdit.Click += btnEdit_Click;

            btnOpen.Location = new Point(232, 220);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(210, 35);
            btnOpen.TabIndex = 2;
            btnOpen.Text = "Открыть";
            btnOpen.Click += btnOpen_Click;

            btnAdd.Location = new Point(12, 260);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(210, 35);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Добавить из списка";
            btnAdd.Click += btnAdd_Click;

            btnRefresh.Location = new Point(232, 260);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(210, 35);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Обновить";
            btnRefresh.Click += btnRefresh_Click;

            btnDelete.Location = new Point(12, 300);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(210, 35);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Удалить";
            btnDelete.Click += btnDelete_Click;

            btnDemoAk.Location = new Point(232, 300);
            btnDemoAk.Name = "btnDemoAk";
            btnDemoAk.Size = new Size(210, 35);
            btnDemoAk.TabIndex = 6;
            btnDemoAk.Text = "АК-74";
            btnDemoAk.Click += btnDemoAk_Click;

            btnDemoM4.Location = new Point(12, 340);
            btnDemoM4.Name = "btnDemoM4";
            btnDemoM4.Size = new Size(210, 35);
            btnDemoM4.TabIndex = 7;
            btnDemoM4.Text = "M4A1";
            btnDemoM4.Click += btnDemoM4_Click;

            btnDemoAkCopy.Location = new Point(232, 340);
            btnDemoAkCopy.Name = "btnDemoAkCopy";
            btnDemoAkCopy.Size = new Size(210, 35);
            btnDemoAkCopy.TabIndex = 8;
            btnDemoAkCopy.Text = "Копия АК-74";
            btnDemoAkCopy.Click += btnDemoAkCopy_Click;

            btnDemoPistol.Location = new Point(12, 380);
            btnDemoPistol.Name = "btnDemoPistol";
            btnDemoPistol.Size = new Size(430, 35);
            btnDemoPistol.TabIndex = 9;
            btnDemoPistol.Text = "Пистолет Макарова";
            btnDemoPistol.Click += btnDemoPistol_Click;

            ClientSize = new Size(454, 440);
            Controls.Add(listBoxWeapons);
            Controls.Add(btnEdit);
            Controls.Add(btnOpen);
            Controls.Add(btnAdd);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnDemoAk);
            Controls.Add(btnDemoM4);
            Controls.Add(btnDemoAkCopy);
            Controls.Add(btnDemoPistol);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Огнестрел";
            ResumeLayout(false);
        }

        private void LoadAvailableWeaponsList()
        {
            _availableWeapons = new List<Weapon>
            {
                new AssaultRifle("АК-74", "5.45×39 мм", 30, 500, 4),
                new AssaultRifle("M4A1", "5.56×45 мм", 30, 550, 5, "Очередь", "Увеличенный магазин"),
                new AssaultRifle("G36", "5.56×45 мм", 30, 600, 6, "Одиночный", "Обычный магазин"),
                new AssaultRifle(new AssaultRifle("АК-74М", "5.45×39 мм", 30, 500, 5), "Очередь", "Увеличенный магазин")
                {
                    Title = "АК-74М с увеличенным магазином"
                },
                new Pistol("Пистолет Макарова", "9×18 мм", 8, "9×18 ПМ", 0.25, 2.10),
                new Pistol("Glock 17", "9×19 мм", 17, "9×19 Parabellum", 0.18, 1.65, "Боевой", "Двуручный хват"),
                new Pistol("Тренировочный пистолет", "9 мм", 10, "Холостой патрон", 0.30, 1.90, "Холостой", "Стандартный хват")
            };
        }

        private void LoadWeapons()
        {
            try
            {
                var assaultRifles = _context.AssaultRifles.AsNoTracking().ToList();
                var pistols = _context.Pistols.AsNoTracking().ToList();

                var allWeapons = new List<Weapon>();
                allWeapons.AddRange(assaultRifles);
                allWeapons.AddRange(pistols);

                listBoxWeapons.DataSource = null;
                listBoxWeapons.DataSource = allWeapons;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки списка оружия: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            try
            {
                _context.Dispose();
                _context = new AppDbContext();
                LoadWeapons();
                MessageBox.Show("Список объектов обновлён.", "Обновление", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обновлении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            if (listBoxWeapons.SelectedItem is not Weapon selected)
            {
                MessageBox.Show("Выберите объект для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var assaultRifle = _context.AssaultRifles.FirstOrDefault(a => a.Id == selected.Id);
            if (assaultRifle != null)
            {
                var editForm = new EditAssaultRifleForm(assaultRifle, _context);
                editForm.ShowDialog();
                LoadWeapons();
                return;
            }

            var pistol = _context.Pistols.FirstOrDefault(p => p.Id == selected.Id);
            if (pistol != null)
            {
                var editForm = new EditPistolForm(pistol, _context);
                editForm.ShowDialog();
                LoadWeapons();
            }
        }

        private void AddWeaponToDatabase(Weapon weapon)
        {
            if (_context.Weapons.Any(w => w.Title == weapon.Title))
                throw new InvalidOperationException("Объект с таким названием уже существует в базе.");

            if (weapon is AssaultRifle assaultRifle)
                _context.AssaultRifles.Add(assaultRifle);
            else if (weapon is Pistol pistol)
                _context.Pistols.Add(pistol);
            else
                throw new InvalidOperationException("Неизвестный тип оружия.");

            _context.SaveChanges();
            LoadWeapons();
        }

        private Weapon CloneWeapon(Weapon selected)
        {
            if (selected is AssaultRifle rifle)
            {
                return new AssaultRifle(rifle.Title, rifle.Caliber, rifle.MagazineCapacity, rifle.EffectiveRange,
                    rifle.AllowedAttachments, rifle.FireMode, rifle.MagazineType)
                {
                    BayonetAttached = rifle.BayonetAttached,
                    StockDetached = rifle.StockDetached
                };
            }

            if (selected is Pistol pistol)
            {
                return new Pistol(pistol.Title, pistol.Caliber, pistol.MagazineCapacity, pistol.AmmoType,
                    pistol.ShotDurationSimulation, pistol.ReloadDurationSimulation, pistol.ShotType, pistol.GripPosition);
            }

            throw new InvalidOperationException("Невозможно скопировать неизвестный тип оружия.");
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            Form selectForm = new Form();
            selectForm.Text = "Выберите объект для добавления";
            selectForm.Width = 430;
            selectForm.Height = 500;
            selectForm.StartPosition = FormStartPosition.CenterParent;

            ListBox listBox = new ListBox();
            listBox.Dock = DockStyle.Fill;
            listBox.DisplayMember = "Title";
            listBox.DataSource = _availableWeapons;

            Panel buttonPanel = new Panel();
            buttonPanel.Dock = DockStyle.Bottom;
            buttonPanel.Height = 60;

            Button btnAddWeapon = new Button();
            btnAddWeapon.Text = "Добавить";
            btnAddWeapon.Size = new Size(150, 35);
            btnAddWeapon.Location = new Point(10, 10);
            btnAddWeapon.Click += (s, args) =>
            {
                if (listBox.SelectedItem is not Weapon selected)
                {
                    MessageBox.Show("Выберите объект.");
                    return;
                }

                try
                {
                    AddWeaponToDatabase(CloneWeapon(selected));
                    MessageBox.Show("Объект добавлен.");
                    selectForm.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            };

            Button btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Size = new Size(100, 35);
            btnCancel.Location = new Point(170, 10);
            btnCancel.Click += (s, args) => selectForm.Close();

            buttonPanel.Controls.Add(btnAddWeapon);
            buttonPanel.Controls.Add(btnCancel);
            selectForm.Controls.Add(listBox);
            selectForm.Controls.Add(buttonPanel);
            selectForm.ShowDialog();
        }

        private void btnOpen_Click(object? sender, EventArgs e)
        {
            if (listBoxWeapons.SelectedItem is not Weapon selected)
            {
                MessageBox.Show("Выберите объект.");
                return;
            }

            var assaultRifle = _context.AssaultRifles.FirstOrDefault(a => a.Id == selected.Id);
            if (assaultRifle != null)
            {
                var form = new AssaultRifleForm(assaultRifle);
                form.Show();
                return;
            }

            var pistol = _context.Pistols.FirstOrDefault(p => p.Id == selected.Id);
            if (pistol != null)
            {
                var form = new PistolForm(pistol);
                form.Show();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (listBoxWeapons.SelectedItem is not Weapon selected)
            {
                MessageBox.Show("Выберите объект.");
                return;
            }

            var result = MessageBox.Show($"Удалить «{selected.Title}»?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                var assaultRifle = _context.AssaultRifles.FirstOrDefault(a => a.Id == selected.Id);
                if (assaultRifle != null)
                {
                    _context.AssaultRifles.Remove(assaultRifle);
                }
                else
                {
                    var pistol = _context.Pistols.FirstOrDefault(p => p.Id == selected.Id);
                    if (pistol != null)
                        _context.Pistols.Remove(pistol);
                }

                _context.SaveChanges();
                LoadWeapons();
                MessageBox.Show("Объект удалён.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message);
            }
        }

        private void btnDemoAk_Click(object? sender, EventArgs e)
        {
            try
            {
                var ak = new AssaultRifle("АК-74", "5.45×39 мм", 30, 500, 4);
                AddWeaponToDatabase(ak);
                MessageBox.Show(ak.GetInfo(), "Штурмовая винтовка добавлена", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDemoM4_Click(object? sender, EventArgs e)
        {
            try
            {
                var m4 = new AssaultRifle("M4A1", "5.56×45 мм", 30, 550, 5, "Очередь", "Увеличенный магазин");
                AddWeaponToDatabase(m4);
                MessageBox.Show(m4.GetInfo(), "Штурмовая винтовка добавлена", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDemoAkCopy_Click(object? sender, EventArgs e)
        {
            try
            {
                var originalAk = _context.AssaultRifles.FirstOrDefault(a => a.Title == "АК-74");
                if (originalAk == null)
                {
                    MessageBox.Show("Сначала создайте АК-74 кнопкой «АК-74».", "Не найдено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var copy = new AssaultRifle(originalAk, "Очередь", "Увеличенный магазин")
                {
                    Title = "АК-74 модифицированный"
                };

                AddWeaponToDatabase(copy);
                MessageBox.Show(copy.GetInfo(), "Копия создана", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDemoPistol_Click(object? sender, EventArgs e)
        {
            try
            {
                var makarov = new Pistol("Пистолет Макарова", "9×18 мм", 8, "9×18 ПМ", 0.25, 2.10);
                AddWeaponToDatabase(makarov);
                MessageBox.Show(makarov.GetInfo(), "Пистолет добавлен", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
