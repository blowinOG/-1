namespace FirearmLabApp
{
    public class WeaponCatalogItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Caliber { get; set; } = string.Empty;
        public int MagazineCapacity { get; set; }
        public string WeaponType { get; set; } = string.Empty;

        // Для штурмовых винтовок.
        public int? EffectiveRange { get; set; }
        public int? AllowedAttachments { get; set; }
        public string? FireMode { get; set; }
        public string? MagazineType { get; set; }

        // Для пистолетов.
        public string? AmmoType { get; set; }
        public double? ShotDurationSimulation { get; set; }
        public double? ReloadDurationSimulation { get; set; }
        public string? ShotType { get; set; }
        public string? GripPosition { get; set; }

        public WeaponCatalogItem()
        {
        }

        public WeaponCatalogItem(string title, string caliber, int magazineCapacity, int effectiveRange,
            int allowedAttachments, string fireMode, string magazineType)
        {
            Title = title;
            Caliber = caliber;
            MagazineCapacity = magazineCapacity;
            WeaponType = "AssaultRifle";
            EffectiveRange = effectiveRange;
            AllowedAttachments = allowedAttachments;
            FireMode = fireMode;
            MagazineType = magazineType;
        }

        public WeaponCatalogItem(string title, string caliber, int magazineCapacity, string ammoType,
            double shotDurationSimulation, double reloadDurationSimulation, string shotType, string gripPosition)
        {
            Title = title;
            Caliber = caliber;
            MagazineCapacity = magazineCapacity;
            WeaponType = "Pistol";
            AmmoType = ammoType;
            ShotDurationSimulation = shotDurationSimulation;
            ReloadDurationSimulation = reloadDurationSimulation;
            ShotType = shotType;
            GripPosition = gripPosition;
        }
    }
}
