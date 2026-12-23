using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ToirApi.Data.Models;

namespace ToirApi.Data;

public partial class ToirContext : DbContext
{
    public ToirContext()
    {
    }

    public ToirContext(DbContextOptions<ToirContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<Brigade> Brigades { get; set; }

    public virtual DbSet<Equipment> Equipment { get; set; }

    public virtual DbSet<EquipmentType> EquipmentTypes { get; set; }

    public virtual DbSet<MaintenanceDuration> MaintenanceDurations { get; set; }

    public virtual DbSet<MaintenanceSchedule> MaintenanceSchedules { get; set; }

    public virtual DbSet<MaintenanceType> MaintenanceTypes { get; set; }

    public virtual DbSet<Material> Materials { get; set; }

    public virtual DbSet<MaterialWriteoff> MaterialWriteoffs { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Specialty> Specialties { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    public virtual DbSet<WorkOrder> WorkOrders { get; set; }

    public virtual DbSet<Worker> Workers { get; set; }

    public virtual DbSet<Workshop> Workshops { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=toire;Username=postgres;Password=123");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("audit_log_pkey");

            entity.ToTable("audit_log");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Action).HasColumnName("action");
            entity.Property(e => e.ColumnName).HasColumnName("column_name");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.EntityType).HasColumnName("entity_type");
            entity.Property(e => e.NewValue).HasColumnName("new_value");
            entity.Property(e => e.OldValue).HasColumnName("old_value");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("audit_log_created_by_fkey");
        });

        modelBuilder.Entity<Brigade>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("brigade_pkey");

            entity.ToTable("brigade");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Specialty).HasColumnName("specialty");
            entity.Property(e => e.Workshop).HasColumnName("workshop");

            entity.HasOne(d => d.SpecialtyNavigation).WithMany(p => p.Brigades)
                .HasForeignKey(d => d.Specialty)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("brigade_specialty_fkey");

            entity.HasOne(d => d.WorkshopNavigation).WithMany(p => p.Brigades)
                .HasForeignKey(d => d.Workshop)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("brigade_workshop_fkey");

            entity.HasMany(d => d.Workers).WithMany(p => p.Brigades)
                .UsingEntity<Dictionary<string, object>>(
                    "BrigadeWorker",
                    r => r.HasOne<Worker>().WithMany()
                        .HasForeignKey("Worker")
                        .HasConstraintName("brigade_worker_worker_fkey"),
                    l => l.HasOne<Brigade>().WithMany()
                        .HasForeignKey("Brigade")
                        .HasConstraintName("brigade_worker_brigade_fkey"),
                    j =>
                    {
                        j.HasKey("Brigade", "Worker").HasName("brigade_worker_pkey");
                        j.ToTable("brigade_worker");
                        j.IndexerProperty<int>("Brigade").HasColumnName("brigade");
                        j.IndexerProperty<int>("Worker").HasColumnName("worker");
                    });
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("equipment_pkey");

            entity.ToTable("equipment");

            entity.HasIndex(e => e.InventoryNum, "equipment_inventory_num_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Commission).HasColumnName("commission");
            entity.Property(e => e.Decommission).HasColumnName("decommission");
            entity.Property(e => e.InventoryNum).HasColumnName("inventory_num");
            entity.Property(e => e.OperationStart).HasColumnName("operation_start");
            entity.Property(e => e.SerialNum).HasColumnName("serial_num");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Supplier).HasColumnName("supplier");
            entity.Property(e => e.TechPass).HasColumnName("tech_pass");
            entity.Property(e => e.Type).HasColumnName("type");
            entity.Property(e => e.Workshop).HasColumnName("workshop");

            entity.HasOne(d => d.SupplierNavigation).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.Supplier)
                .HasConstraintName("equipment_supplier_fkey");

            entity.HasOne(d => d.TypeNavigation).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.Type)
                .HasConstraintName("equipment_type_fkey");

            entity.HasOne(d => d.WorkshopNavigation).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.Workshop)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("equipment_workshop_fkey");
        });

        modelBuilder.Entity<EquipmentType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("equipment_type_pkey");

            entity.ToTable("equipment_type");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Model).HasColumnName("model");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Warranty).HasColumnName("warranty");
            entity.Property(e => e.WarrantyUnit).HasColumnName("warranty_unit");

            entity.HasOne(d => d.WarrantyUnitNavigation).WithMany(p => p.EquipmentTypes)
                .HasForeignKey(d => d.WarrantyUnit)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("equipment_type_warranty_unit_fkey");
        });

        modelBuilder.Entity<MaintenanceDuration>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("maintenance_duration_pkey");

            entity.ToTable("maintenance_duration");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.EquipmentType).HasColumnName("equipment_type");
            entity.Property(e => e.MaintenanceType).HasColumnName("maintenance_type");
            entity.Property(e => e.MaxDuration)
                .HasPrecision(10, 2)
                .HasColumnName("max_duration");
            entity.Property(e => e.MinDuration)
                .HasPrecision(10, 2)
                .HasColumnName("min_duration");

            entity.HasOne(d => d.EquipmentTypeNavigation).WithMany(p => p.MaintenanceDurations)
                .HasForeignKey(d => d.EquipmentType)
                .HasConstraintName("maintenance_duration_equipment_type_fkey");

            entity.HasOne(d => d.MaintenanceTypeNavigation).WithMany(p => p.MaintenanceDurations)
                .HasForeignKey(d => d.MaintenanceType)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("maintenance_duration_maintenance_type_fkey");
        });

        modelBuilder.Entity<MaintenanceSchedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("maintenance_schedule_pkey");

            entity.ToTable("maintenance_schedule");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Brigade).HasColumnName("brigade");
            entity.Property(e => e.Equipment).HasColumnName("equipment");
            entity.Property(e => e.MaintenanceType).HasColumnName("maintenance_type");
            entity.Property(e => e.PlannedDate).HasColumnName("planned_date");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'запланировано'::text")
                .HasColumnName("status");
            entity.Property(e => e.WorkOrder).HasColumnName("work_order");

            entity.HasOne(d => d.BrigadeNavigation).WithMany(p => p.MaintenanceSchedules)
                .HasForeignKey(d => d.Brigade)
                .HasConstraintName("maintenance_schedule_brigade_fkey");

            entity.HasOne(d => d.EquipmentNavigation).WithMany(p => p.MaintenanceSchedules)
                .HasForeignKey(d => d.Equipment)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("maintenance_schedule_equipment_fkey");

            entity.HasOne(d => d.MaintenanceTypeNavigation).WithMany(p => p.MaintenanceSchedules)
                .HasForeignKey(d => d.MaintenanceType)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("maintenance_schedule_maintenance_type_fkey");

            entity.HasOne(d => d.WorkOrderNavigation).WithMany(p => p.MaintenanceSchedules)
                .HasForeignKey(d => d.WorkOrder)
                .HasConstraintName("maintenance_schedule_work_order_fkey");
        });

        modelBuilder.Entity<MaintenanceType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("maintenance_type_pkey");

            entity.ToTable("maintenance_type");

            entity.HasIndex(e => e.Code, "maintenance_type_code_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Periodicity).HasColumnName("periodicity");
            entity.Property(e => e.PeriodicityUnit).HasColumnName("periodicity_unit");
            entity.Property(e => e.ShutdownRequired)
                .HasDefaultValue(false)
                .HasColumnName("shutdown_required");

            entity.HasOne(d => d.PeriodicityUnitNavigation).WithMany(p => p.MaintenanceTypes)
                .HasForeignKey(d => d.PeriodicityUnit)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("maintenance_type_periodicity_unit_fkey");
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("material_pkey");

            entity.ToTable("material");

            entity.HasIndex(e => e.Code, "material_code_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.CurrentQuantity)
                .HasPrecision(10, 2)
                .HasColumnName("current_quantity");
            entity.Property(e => e.Location).HasColumnName("location");
            entity.Property(e => e.MinQuantity)
                .HasPrecision(10, 2)
                .HasColumnName("min_quantity");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");
            entity.Property(e => e.Supplier).HasColumnName("supplier");
            entity.Property(e => e.Unit).HasColumnName("unit");

            entity.HasOne(d => d.SupplierNavigation).WithMany(p => p.Materials)
                .HasForeignKey(d => d.Supplier)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("material_supplier_fkey");

            entity.HasOne(d => d.UnitNavigation).WithMany(p => p.Materials)
                .HasForeignKey(d => d.Unit)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("material_unit_fkey");
        });

        modelBuilder.Entity<MaterialWriteoff>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("material_writeoffs_pkey");

            entity.ToTable("material_writeoffs");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.Material).HasColumnName("material");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");
            entity.Property(e => e.Quantity)
                .HasPrecision(10, 2)
                .HasColumnName("quantity");
            entity.Property(e => e.WorkOrder).HasColumnName("work_order");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MaterialWriteoffs)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("material_writeoffs_created_by_fkey");

            entity.HasOne(d => d.MaterialNavigation).WithMany(p => p.MaterialWriteoffs)
                .HasForeignKey(d => d.Material)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("material_writeoffs_material_fkey");

            entity.HasOne(d => d.WorkOrderNavigation).WithMany(p => p.MaterialWriteoffs)
                .HasForeignKey(d => d.WorkOrder)
                .HasConstraintName("material_writeoffs_work_order_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("role_pkey");

            entity.ToTable("role");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<Specialty>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("specialty_pkey");

            entity.ToTable("specialty");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("supplier_pkey");

            entity.ToTable("supplier");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("unit_pkey");

            entity.ToTable("unit");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<WorkOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("work_order_pkey");

            entity.ToTable("work_order");

            entity.HasIndex(e => e.Code, "work_order_code_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ActualEnd).HasColumnName("actual_end");
            entity.Property(e => e.ActualStart).HasColumnName("actual_start");
            entity.Property(e => e.Brigade).HasColumnName("brigade");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DowntimeHours)
                .HasPrecision(10, 2)
                .HasComputedColumnSql("(EXTRACT(epoch FROM (actual_end - actual_start)) / (3600)::numeric)", false)
                .HasColumnName("downtime_hours");
            entity.Property(e => e.Equipment).HasColumnName("equipment");
            entity.Property(e => e.MaintenanceType).HasColumnName("maintenance_type");
            entity.Property(e => e.PlannedEnd).HasColumnName("planned_end");
            entity.Property(e => e.PlannedStart).HasColumnName("planned_start");
            entity.Property(e => e.Priority).HasColumnName("priority");
            entity.Property(e => e.Reason).HasColumnName("reason");
            entity.Property(e => e.Report).HasColumnName("report");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'создана'::text")
                .HasColumnName("status");
            entity.Property(e => e.Type)
                .HasDefaultValueSql("'текущая'::text")
                .HasColumnName("type");
            entity.Property(e => e.Workshop).HasColumnName("workshop");

            entity.HasOne(d => d.BrigadeNavigation).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.Brigade)
                .HasConstraintName("work_order_brigade_fkey");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("work_order_created_by_fkey");

            entity.HasOne(d => d.EquipmentNavigation).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.Equipment)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("work_order_equipment_fkey");

            entity.HasOne(d => d.MaintenanceTypeNavigation).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.MaintenanceType)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("work_order_maintenance_type_fkey");

            entity.HasOne(d => d.WorkshopNavigation).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.Workshop)
                .HasConstraintName("work_order_workshop_fkey");
        });

        modelBuilder.Entity<Worker>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("worker_pkey");

            entity.ToTable("worker");

            entity.HasIndex(e => e.Email, "worker_email_key").IsUnique();

            entity.HasIndex(e => e.Phone, "worker_phone_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("created_at");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.FirstName).HasColumnName("first_name");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.LastName).HasColumnName("last_name");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.Phone).HasColumnName("phone");
            entity.Property(e => e.Role).HasColumnName("role");
            entity.Property(e => e.SecondName).HasColumnName("second_name");

            entity.HasOne(d => d.RoleNavigation).WithMany(p => p.Workers)
                .HasForeignKey(d => d.Role)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("worker_role_fkey");
        });

        modelBuilder.Entity<Workshop>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("workshop_pkey");

            entity.ToTable("workshop");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Master).HasColumnName("master");
            entity.Property(e => e.Name).HasColumnName("name");

            entity.HasOne(d => d.MasterNavigation).WithMany(p => p.Workshops)
                .HasForeignKey(d => d.Master)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("workshop_master_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
