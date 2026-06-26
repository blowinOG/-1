using Microsoft.EntityFrameworkCore;

namespace FirearmLabApp
{
    public class AppDbContext : DbContext
    {
        public DbSet<Weapon> Weapons { get; set; }
        public DbSet<AssaultRifle> AssaultRifles { get; set; }
        public DbSet<Pistol> Pistols { get; set; }
        public DbSet<WeaponCatalogItem> WeaponCatalogItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Database=firearm_lab_db;Username=postgres;Password=1234");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Родительская таблица weapons: базовый класс «Оружие».
            modelBuilder.Entity<Weapon>(entity =>
            {
                entity.ToTable("weapons");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.Title).HasColumnName("title").IsRequired().HasMaxLength(200);
                entity.Property(e => e.Caliber).HasColumnName("caliber").IsRequired().HasMaxLength(50);
                entity.Property(e => e.MagazineCapacity).HasColumnName("magazine_capacity");
                entity.Property(e => e.CurrentAmmo).HasColumnName("current_ammo");
                entity.Property(e => e.WeaponType).HasColumnName("weapon_type").HasMaxLength(30);
                entity.UseTptMappingStrategy();
            });

            // Дочерняя таблица assault_rifles: штурмовые винтовки.
            modelBuilder.Entity<AssaultRifle>(entity =>
            {
                entity.ToTable("assault_rifles");
                entity.Property(e => e.EffectiveRange).HasColumnName("effective_range");
                entity.Property(e => e.AllowedAttachments).HasColumnName("allowed_attachments");
                entity.Property(e => e.FireMode).HasColumnName("fire_mode").HasMaxLength(30);
                entity.Property(e => e.MagazineType).HasColumnName("magazine_type").HasMaxLength(40);
                entity.Property(e => e.BayonetAttached).HasColumnName("bayonet_attached");
                entity.Property(e => e.StockDetached).HasColumnName("stock_detached");
            });

            // Дочерняя таблица pistols: пистолеты.
            modelBuilder.Entity<Pistol>(entity =>
            {
                entity.ToTable("pistols");
                entity.Property(e => e.AmmoType).HasColumnName("ammo_type").HasMaxLength(80);
                entity.Property(e => e.ShotDurationSimulation).HasColumnName("shot_duration_simulation");
                entity.Property(e => e.ReloadDurationSimulation).HasColumnName("reload_duration_simulation");
                entity.Property(e => e.ShotType).HasColumnName("shot_type").HasMaxLength(30);
                entity.Property(e => e.GripPosition).HasColumnName("grip_position").HasMaxLength(60);
            });

            // Справочник доступных объектов для добавления через форму.
            modelBuilder.Entity<WeaponCatalogItem>(entity =>
            {
                entity.ToTable("weapon_catalog_items");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.Title).HasColumnName("title");
                entity.Property(e => e.Caliber).HasColumnName("caliber");
                entity.Property(e => e.MagazineCapacity).HasColumnName("magazine_capacity");
                entity.Property(e => e.WeaponType).HasColumnName("weapon_type");
                entity.Property(e => e.EffectiveRange).HasColumnName("effective_range");
                entity.Property(e => e.AllowedAttachments).HasColumnName("allowed_attachments");
                entity.Property(e => e.FireMode).HasColumnName("fire_mode");
                entity.Property(e => e.MagazineType).HasColumnName("magazine_type");
                entity.Property(e => e.AmmoType).HasColumnName("ammo_type");
                entity.Property(e => e.ShotDurationSimulation).HasColumnName("shot_duration_simulation");
                entity.Property(e => e.ReloadDurationSimulation).HasColumnName("reload_duration_simulation");
                entity.Property(e => e.ShotType).HasColumnName("shot_type");
                entity.Property(e => e.GripPosition).HasColumnName("grip_position");
            });
        }
    }
}
