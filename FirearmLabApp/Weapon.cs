using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FirearmLabApp
{
    public abstract class Weapon
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        private string _title = string.Empty;
        private string _caliber = string.Empty;
        private int _magazineCapacity;
        private int _currentAmmo;
        private string _weaponType = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название оружия не может быть пустым");
                _title = value.Trim();
            }
        }

        [Required]
        [MaxLength(50)]
        public string Caliber
        {
            get => _caliber;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Калибр не может быть пустым");
                _caliber = value.Trim();
            }
        }

        public int MagazineCapacity
        {
            get => _magazineCapacity;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Вместимость магазина должна быть больше 0");
                _magazineCapacity = value;
                if (_currentAmmo > _magazineCapacity)
                    _currentAmmo = _magazineCapacity;
            }
        }

        public int CurrentAmmo
        {
            get => _currentAmmo;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Количество патронов не может быть отрицательным");
                _currentAmmo = value;
            }
        }

        [MaxLength(30)]
        public string WeaponType
        {
            get => _weaponType;
            set => _weaponType = value ?? string.Empty;
        }

        protected Weapon()
        {
        }

        protected Weapon(string title, string caliber, int magazineCapacity, string weaponType)
        {
            Title = title;
            Caliber = caliber;
            MagazineCapacity = magazineCapacity;
            CurrentAmmo = magazineCapacity;
            WeaponType = weaponType;
        }

        // Собственная функция родительского класса: выстрелить.
        public virtual string Shoot()
        {
            if (CurrentAmmo <= 0)
                return $"{Title}: магазин пуст. Требуется перезарядка.";

            CurrentAmmo--;
            return $"{Title}: произведён одиночный выстрел. Осталось патронов: {CurrentAmmo}/{MagazineCapacity}.";
        }

        // Собственная функция родительского класса: перезарядить.
        public virtual string Reload()
        {
            CurrentAmmo = MagazineCapacity;
            return $"{Title}: выполнена стандартная перезарядка. Патронов: {CurrentAmmo}/{MagazineCapacity}.";
        }

        public virtual string GetInfo()
        {
            return $"Название: {Title}\n" +
                   $"Родительский класс: Оружие\n" +
                   $"Тип: {WeaponType}\n" +
                   $"Калибр: {Caliber}\n" +
                   $"Вместимость магазина: {MagazineCapacity}\n" +
                   $"Патронов в магазине: {CurrentAmmo}";
        }

        public abstract string GetDescription();
        public abstract string GetDetails();

        public override string ToString()
        {
            return $"{Title} — {WeaponType} (ID: {Id})";
        }
    }
}
