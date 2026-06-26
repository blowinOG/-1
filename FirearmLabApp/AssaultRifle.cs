using System.ComponentModel.DataAnnotations;

namespace FirearmLabApp
{
    public class AssaultRifle : Weapon
    {
        private int _effectiveRange;
        private int _allowedAttachments;
        private string _fireMode = "Одиночный";
        private string _magazineType = "Обычный магазин";
        private bool _bayonetAttached;
        private bool _stockDetached;

        public int EffectiveRange
        {
            get => _effectiveRange;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Дальность поражения должна быть больше 0");
                _effectiveRange = value;
            }
        }

        public int AllowedAttachments
        {
            get => _allowedAttachments;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Количество допустимых обвесов не может быть отрицательным");
                _allowedAttachments = value;
            }
        }

        [Required]
        [MaxLength(30)]
        public string FireMode
        {
            get => _fireMode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Режим выстрела не может быть пустым");
                _fireMode = value.Trim();
            }
        }

        [Required]
        [MaxLength(40)]
        public string MagazineType
        {
            get => _magazineType;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Тип магазина не может быть пустым");
                _magazineType = value.Trim();
            }
        }

        public bool BayonetAttached
        {
            get => _bayonetAttached;
            set => _bayonetAttached = value;
        }

        public bool StockDetached
        {
            get => _stockDetached;
            set => _stockDetached = value;
        }

        public AssaultRifle() : base()
        {
            WeaponType = "Штурмовая винтовка";
        }

        // Конструктор 1: основной.
        public AssaultRifle(string title, string caliber, int magazineCapacity, int effectiveRange, int allowedAttachments)
            : base(title, caliber, magazineCapacity, "Штурмовая винтовка")
        {
            EffectiveRange = effectiveRange;
            AllowedAttachments = allowedAttachments;
            FireMode = "Одиночный";
            MagazineType = "Обычный магазин";
        }

        // Конструктор 2: с заданным режимом огня и типом магазина.
        public AssaultRifle(string title, string caliber, int magazineCapacity, int effectiveRange, int allowedAttachments,
            string fireMode, string magazineType)
            : base(title, caliber, magazineCapacity, "Штурмовая винтовка")
        {
            EffectiveRange = effectiveRange;
            AllowedAttachments = allowedAttachments;
            FireMode = fireMode;
            MagazineType = magazineType;
        }

        // Конструктор 3: копирование с изменением режима и магазина.
        public AssaultRifle(AssaultRifle other, string newFireMode, string newMagazineType)
            : base(other.Title, other.Caliber, other.MagazineCapacity, "Штурмовая винтовка")
        {
            EffectiveRange = other.EffectiveRange;
            AllowedAttachments = other.AllowedAttachments;
            FireMode = newFireMode;
            MagazineType = newMagazineType;
            BayonetAttached = other.BayonetAttached;
            StockDetached = other.StockDetached;
        }

        // Перекрытая функция: выстрелить очередью/одиночно.
        public override string Shoot()
        {
            if (CurrentAmmo <= 0)
                return $"{Title}: магазин пуст. Требуется перезарядка.";

            int spentAmmo = FireMode.Equals("Очередь", StringComparison.OrdinalIgnoreCase) ? Math.Min(3, CurrentAmmo) : 1;
            CurrentAmmo -= spentAmmo;

            string modeText = spentAmmo > 1 ? "очередью" : "одиночно";
            return $"{Title}: выстрел {modeText}. Израсходовано патронов: {spentAmmo}. Осталось: {CurrentAmmo}/{MagazineCapacity}.";
        }

        // Перекрытая функция: перезарядить обычным или увеличенным магазином.
        public override string Reload()
        {
            int loadedAmmo = MagazineType.Equals("Увеличенный магазин", StringComparison.OrdinalIgnoreCase)
                ? MagazineCapacity + 15
                : MagazineCapacity;

            CurrentAmmo = loadedAmmo;
            return $"{Title}: перезарядка выполнена. Тип магазина: {MagazineType}. Патронов: {CurrentAmmo}.";
        }

        // Собственная функция дочернего класса.
        public string AttachBayonet()
        {
            if (BayonetAttached)
                return $"{Title}: штык-нож уже примкнут.";

            BayonetAttached = true;
            return $"{Title}: штык-нож примкнут.";
        }

        // Собственная функция дочернего класса.
        public string DetachStock()
        {
            if (StockDetached)
                return $"{Title}: приклад уже отсоединён.";

            StockDetached = true;
            return $"{Title}: приклад отсоединён.";
        }

        public override string GetInfo()
        {
            return base.GetInfo() +
                   $"\nДальность поражения: {EffectiveRange} м" +
                   $"\nДопустимых обвесов: {AllowedAttachments}" +
                   $"\nРежим выстрела: {FireMode}" +
                   $"\nТип магазина: {MagazineType}" +
                   $"\nШтык-нож: {(BayonetAttached ? "примкнут" : "не примкнут")}" +
                   $"\nПриклад: {(StockDetached ? "отсоединён" : "установлен")}";
        }

        public override string GetDescription()
        {
            return $"Штурмовая винтовка {Title}: калибр {Caliber}, дальность поражения {EffectiveRange} м, режим огня — {FireMode}.";
        }

        public override string GetDetails()
        {
            return $"Дочерний класс: штурмовые винтовки\n" +
                   $"Унаследованные функции: выстрелить, перезарядить\n" +
                   $"Перекрытые функции: выстрелить(очередью/одиночно), перезарядить(обычный/увеличенный магазин)\n" +
                   $"Собственные данные: дальность поражения, количество допустимых обвесов\n" +
                   $"Собственные функции: примкнуть штык-нож, отсоединить приклад";
        }
    }
}
