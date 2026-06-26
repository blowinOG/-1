using System.ComponentModel.DataAnnotations;

namespace FirearmLabApp
{
    public class Pistol : Weapon
    {
        private string _ammoType = string.Empty;
        private double _shotDurationSimulation;
        private double _reloadDurationSimulation;
        private string _shotType = "Боевой";
        private string _gripPosition = "Стандартный хват";

        [Required]
        [MaxLength(80)]
        public string AmmoType
        {
            get => _ammoType;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Тип патрона не может быть пустым");
                _ammoType = value.Trim();
            }
        }

        public double ShotDurationSimulation
        {
            get => _shotDurationSimulation;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Имитация длительности выстрела должна быть больше 0");
                _shotDurationSimulation = value;
            }
        }

        public double ReloadDurationSimulation
        {
            get => _reloadDurationSimulation;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Имитация длительности перезарядки должна быть больше 0");
                _reloadDurationSimulation = value;
            }
        }

        [Required]
        [MaxLength(30)]
        public string ShotType
        {
            get => _shotType;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Тип выстрела не может быть пустым");
                _shotType = value.Trim();
            }
        }

        [Required]
        [MaxLength(60)]
        public string GripPosition
        {
            get => _gripPosition;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Позиция хвата не может быть пустой");
                _gripPosition = value.Trim();
            }
        }

        public Pistol() : base()
        {
            WeaponType = "Пистолет";
        }

        // Конструктор 1: основной.
        public Pistol(string title, string caliber, int magazineCapacity, string ammoType,
            double shotDurationSimulation, double reloadDurationSimulation)
            : base(title, caliber, magazineCapacity, "Пистолет")
        {
            AmmoType = ammoType;
            ShotDurationSimulation = shotDurationSimulation;
            ReloadDurationSimulation = reloadDurationSimulation;
            ShotType = "Боевой";
            GripPosition = "Стандартный хват";
        }

        // Конструктор 2: с заданным типом выстрела и хватом.
        public Pistol(string title, string caliber, int magazineCapacity, string ammoType,
            double shotDurationSimulation, double reloadDurationSimulation, string shotType, string gripPosition)
            : base(title, caliber, magazineCapacity, "Пистолет")
        {
            AmmoType = ammoType;
            ShotDurationSimulation = shotDurationSimulation;
            ReloadDurationSimulation = reloadDurationSimulation;
            ShotType = shotType;
            GripPosition = gripPosition;
        }

        // Перекрытая функция: выстрел холостой/боевой.
        public override string Shoot()
        {
            if (CurrentAmmo <= 0)
                return $"{Title}: магазин пуст. Требуется перезарядка.";

            CurrentAmmo--;
            return $"{Title}: выполнен {ShotType.ToLower()} выстрел. Имитация длительности: {ShotDurationSimulation:0.00} сек. Осталось: {CurrentAmmo}/{MagazineCapacity}.";
        }

        // Перекрытая функция: имитация длительности перезарядки.
        public override string Reload()
        {
            CurrentAmmo = MagazineCapacity;
            return $"{Title}: перезарядка выполнена. Имитация длительности перезарядки: {ReloadDurationSimulation:0.00} сек. Патронов: {CurrentAmmo}/{MagazineCapacity}.";
        }

        // Собственная функция дочернего класса.
        public string ChangeGripPosition(string newGripPosition)
        {
            GripPosition = newGripPosition;
            return $"{Title}: позиция хвата изменена на «{GripPosition}».";
        }

        // Собственная функция дочернего класса.
        public string CalculateBulletTrajectory(double distanceMeters, double angleDegrees)
        {
            if (distanceMeters <= 0)
                throw new ArgumentException("Дистанция должна быть больше 0");

            const double startSpeed = 315.0;
            const double gravity = 9.81;
            double angleRadians = angleDegrees * Math.PI / 180.0;
            double time = distanceMeters / (startSpeed * Math.Cos(angleRadians));
            double height = startSpeed * Math.Sin(angleRadians) * time - gravity * time * time / 2.0;

            return $"Расчёт траектории для {Title}\n" +
                   $"Дистанция: {distanceMeters:0.0} м\n" +
                   $"Угол: {angleDegrees:0.0}°\n" +
                   $"Оценочное отклонение по высоте: {height:0.00} м\n" +
                   $"Время полёта: {time:0.00} сек.";
        }

        public override string GetInfo()
        {
            return base.GetInfo() +
                   $"\nТип патрона: {AmmoType}" +
                   $"\nТип выстрела: {ShotType}" +
                   $"\nИмитация длительности выстрела: {ShotDurationSimulation:0.00} сек" +
                   $"\nИмитация длительности перезарядки: {ReloadDurationSimulation:0.00} сек" +
                   $"\nПозиция хвата: {GripPosition}";
        }

        public override string GetDescription()
        {
            return $"Пистолет {Title}: калибр {Caliber}, тип патрона — {AmmoType}, тип выстрела — {ShotType}.";
        }

        public override string GetDetails()
        {
            return $"Дочерний класс: пистолеты\n" +
                   $"Унаследованные функции: выстрелить, перезарядить\n" +
                   $"Перекрытые функции: имитация длительности перезарядки, выстрел(холостой/боевой)\n" +
                   $"Собственные данные: тип патрона, имитация длительности выстрела\n" +
                   $"Собственные функции: смена позиции хвата, расчёт траектории полёта пули";
        }
    }
}
