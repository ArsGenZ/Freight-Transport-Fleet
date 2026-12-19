using System;
using System.Collections.Generic;
using FreightTransportFleet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FreightTransportFleet.Infrastructure.Data;

/// <summary>
/// Контекст базы данных PostgreSQL «TransportFleetDB»: наборы сущностей
/// и правила их отображения на таблицы (EF Core, подход Database First).
/// </summary>
public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    /// <summary>Наборы данных (таблицы) для каждой сущности автопарка.</summary>
    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Driver> Drivers { get; set; }

    public virtual DbSet<FuelTransaction> FuelTransactions { get; set; }

    public virtual DbSet<Maintenance> Maintenances { get; set; }

    public virtual DbSet<Trip> Trips { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Vehicle> Vehicles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Расширение citext — регистронезависимый текст (логин, госномер)
        modelBuilder.HasPostgresExtension("citext");

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("audit_log_pkey");

            // Конфигурация таблицы журнала действий
            entity.ToTable("audit_log", tb => tb.HasComment("Журнал действий пользователей"));

            entity.HasIndex(e => e.CreatedAt, "ix_audit_created").IsDescending();

            entity.HasIndex(e => new { e.EntityType, e.EntityId }, "ix_audit_entity");

            entity.HasIndex(e => e.UserId, "ix_audit_user");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Action)
                .HasMaxLength(20)
                .HasColumnName("action");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Details).HasColumnName("details");
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.EntityType)
                .HasMaxLength(50)
                .HasColumnName("entity_type");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_audit_user");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("customers_pkey");

            // Конфигурация таблицы заказчиков
            entity.ToTable("customers", tb => tb.HasComment("Заказчики перевозок"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(300)
                .HasColumnName("address");
            entity.Property(e => e.ContactPerson)
                .HasMaxLength(150)
                .HasColumnName("contact_person");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.Inn)
                .HasMaxLength(12)
                .HasColumnName("inn");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
        });

        modelBuilder.Entity<Driver>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("drivers_pkey");

            // Конфигурация таблицы водителей
            entity.ToTable("drivers", tb => tb.HasComment("Водители: документы, стаж, статус"));

            entity.HasIndex(e => e.LicenseNumber, "ux_drivers_license").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BirthDate).HasColumnName("birth_date");
            entity.Property(e => e.FirstName)
                .HasMaxLength(60)
                .HasColumnName("first_name");
            entity.Property(e => e.HireDate).HasColumnName("hire_date");
            entity.Property(e => e.LastName)
                .HasMaxLength(60)
                .HasColumnName("last_name");
            entity.Property(e => e.LicenseExpiryDate).HasColumnName("license_expiry_date");
            entity.Property(e => e.LicenseNumber)
                .HasMaxLength(20)
                .HasColumnName("license_number");
            entity.Property(e => e.MiddleName)
                .HasMaxLength(60)
                .HasColumnName("middle_name");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Active'::character varying")
                .HasColumnName("status");
        });

        modelBuilder.Entity<FuelTransaction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("fuel_transactions_pkey");

            // Конфигурация таблицы заправок
            entity.ToTable("fuel_transactions", tb => tb.HasComment("Заправки: топливо, объём, стоимость, одометр"));

            entity.HasIndex(e => e.DriverId, "ix_fuel_driver");

            entity.HasIndex(e => new { e.VehicleId, e.FuelDate }, "ix_fuel_vehicle_date").IsDescending(false, true);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DriverId).HasColumnName("driver_id");
            entity.Property(e => e.FuelDate).HasColumnName("fuel_date");
            entity.Property(e => e.FuelType)
                .HasMaxLength(20)
                .HasComment("Diesel=Дизель, AI92=АИ-92, AI95=АИ-95, Gas=Газ")
                .HasColumnName("fuel_type");
            entity.Property(e => e.Notes)
                .HasMaxLength(500)
                .HasColumnName("notes");
            entity.Property(e => e.OdometerKm).HasColumnName("odometer_km");
            entity.Property(e => e.PricePerLiter)
                .HasPrecision(10, 2)
                .HasColumnName("price_per_liter");
            entity.Property(e => e.QuantityLiters).HasColumnName("quantity_liters");
            entity.Property(e => e.TotalCost)
                .HasPrecision(12, 2)
                .HasColumnName("total_cost");
            entity.Property(e => e.VehicleId).HasColumnName("vehicle_id");

            entity.HasOne(d => d.Driver).WithMany(p => p.FuelTransactions)
                .HasForeignKey(d => d.DriverId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_fuel_driver");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.FuelTransactions)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_fuel_vehicle");
        });

        modelBuilder.Entity<Maintenance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("maintenances_pkey");

            // Конфигурация таблицы ТО и ремонтов
            entity.ToTable("maintenances", tb => tb.HasComment("Журнал технического обслуживания и ремонтов"));

            entity.HasIndex(e => new { e.VehicleId, e.ServiceDate }, "ix_maint_vehicle_date").IsDescending(false, true);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Cost)
                .HasPrecision(12, 2)
                .HasColumnName("cost");
            entity.Property(e => e.Description)
                .HasMaxLength(1000)
                .HasColumnName("description");
            entity.Property(e => e.MileageAtService).HasColumnName("mileage_at_service");
            entity.Property(e => e.NextServiceDate).HasColumnName("next_service_date");
            entity.Property(e => e.ServiceDate).HasColumnName("service_date");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .HasColumnName("type");
            entity.Property(e => e.VehicleId).HasColumnName("vehicle_id");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.Maintenances)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_maint_vehicle");
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("trips_pkey");

            // Конфигурация таблицы рейсов
            entity.ToTable("trips", tb => tb.HasComment("Рейсы: заявка + путевой лист"));

            entity.HasIndex(e => e.CustomerId, "ix_trips_customer");

            entity.HasIndex(e => new { e.DriverId, e.DepartureDate }, "ix_trips_driver_date");

            entity.HasIndex(e => new { e.Status, e.DepartureDate }, "ix_trips_status_date");

            entity.HasIndex(e => new { e.VehicleId, e.DepartureDate }, "ix_trips_vehicle_date");

            entity.HasIndex(e => e.TripNumber, "ux_trips_number").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ArrivalDate)
                .HasComment("NULL, если рейс ещё в пути")
                .HasColumnName("arrival_date");
            entity.Property(e => e.Cost)
                .HasPrecision(12, 2)
                .HasColumnName("cost");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.DepartureDate).HasColumnName("departure_date");
            entity.Property(e => e.DestinationCity)
                .HasMaxLength(120)
                .HasColumnName("destination_city");
            entity.Property(e => e.DistanceKm).HasColumnName("distance_km");
            entity.Property(e => e.DriverId).HasColumnName("driver_id");
            entity.Property(e => e.Notes)
                .HasMaxLength(1000)
                .HasColumnName("notes");
            entity.Property(e => e.OriginCity)
                .HasMaxLength(120)
                .HasColumnName("origin_city");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Planned'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.TripNumber)
                .HasMaxLength(20)
                .HasColumnName("trip_number");
            entity.Property(e => e.VehicleId).HasColumnName("vehicle_id");

            entity.HasOne(d => d.Customer).WithMany(p => p.Trips)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_trips_customer");

            entity.HasOne(d => d.Driver).WithMany(p => p.Trips)
                .HasForeignKey(d => d.DriverId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_trips_driver");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.Trips)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_trips_vehicle");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            // Конфигурация таблицы пользователей
            entity.ToTable("users", tb => tb.HasComment("Пользователи системы и их роли"));

            entity.HasIndex(e => e.Username, "ux_users_username").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FullName)
                .HasMaxLength(150)
                .HasColumnName("full_name");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasComment("PBKDF2-хэш пароля (Base64), соль внутри строки")
                .HasColumnName("password_hash");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasColumnName("role");
            entity.Property(e => e.Username)
                .HasColumnType("citext")
                .HasColumnName("username");
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("vehicles_pkey");

            // Конфигурация таблицы транспортных средств
            entity.ToTable("vehicles", tb => tb.HasComment("Автопарк: характеристики и состояние ТС"));

            entity.HasIndex(e => e.PlateNumber, "ux_vehicles_plate").IsUnique();

            entity.HasIndex(e => e.Vin, "ux_vehicles_vin").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Brand)
                .HasMaxLength(60)
                .HasColumnName("brand");
            entity.Property(e => e.CapacityKg).HasColumnName("capacity_kg");
            entity.Property(e => e.Mileage).HasColumnName("mileage");
            entity.Property(e => e.Model)
                .HasMaxLength(60)
                .HasColumnName("model");
            entity.Property(e => e.PlateNumber)
                .HasColumnType("citext")
                .HasColumnName("plate_number");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Active'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .HasColumnName("type");
            entity.Property(e => e.Vin)
                .HasMaxLength(17)
                .HasColumnName("vin");
            entity.Property(e => e.Year).HasColumnName("year");
        });

        // Подключение дополнительной конфигурации из других частей partial-класса
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
