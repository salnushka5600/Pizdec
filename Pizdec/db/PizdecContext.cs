using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace Pizdec.db;

public partial class PizdecContext : DbContext
{
    public PizdecContext()
    {
    }

    public PizdecContext(DbContextOptions<PizdecContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Application> Applications { get; set; }

    public virtual DbSet<ApplicationType> ApplicationTypes { get; set; }

    public virtual DbSet<Departament> Departaments { get; set; }

    public virtual DbSet<Emploee> Emploees { get; set; }

    public virtual DbSet<GroupApplicationContact> GroupApplicationContacts { get; set; }

    public virtual DbSet<PersonalVisitor> PersonalVisitors { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("userid=student;password=student;database=pizdec;server=192.168.200.13", Microsoft.EntityFrameworkCore.ServerVersion.Parse("10.3.39-mariadb"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Application>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Application");

            entity.HasIndex(e => e.ApplicationTypeId, "FK_Application_ApplicationType_Id");

            entity.HasIndex(e => e.DepartamentId, "FK_Application_Departament_Id");

            entity.HasIndex(e => e.EmploeeId, "FK_Application_Emploee_Id");

            entity.HasIndex(e => e.StatusId, "FK_Application_Status_Id");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.ApplicantEmail)
                .HasMaxLength(255)
                .HasColumnName("Applicant_email");
            entity.Property(e => e.ApplicationTypeId).HasColumnType("int(11)");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("Created_at");
            entity.Property(e => e.DepartamentId)
                .HasColumnType("int(11)")
                .HasColumnName("Departament_Id");
            entity.Property(e => e.EmploeeId)
                .HasColumnType("int(11)")
                .HasColumnName("Emploee_Id");
            entity.Property(e => e.EndDate).HasColumnName("End_date");
            entity.Property(e => e.RejectionReason)
                .HasMaxLength(255)
                .HasColumnName("Rejection_reason");
            entity.Property(e => e.StartDate).HasColumnName("Start_date");
            entity.Property(e => e.StatusId).HasColumnType("int(11)");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("Updated_at");

            entity.HasOne(d => d.ApplicationType).WithMany(p => p.Applications)
                .HasForeignKey(d => d.ApplicationTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Application_ApplicationType_Id");

            entity.HasOne(d => d.Departament).WithMany(p => p.Applications)
                .HasForeignKey(d => d.DepartamentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Application_Departament_Id");

            entity.HasOne(d => d.Emploee).WithMany(p => p.Applications)
                .HasForeignKey(d => d.EmploeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Application_Emploee_Id");

            entity.HasOne(d => d.Status).WithMany(p => p.Applications)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Application_Status_Id");
        });

        modelBuilder.Entity<ApplicationType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("ApplicationType");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Val).HasMaxLength(255);
        });

        modelBuilder.Entity<Departament>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Departament");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Code).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<Emploee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Emploee");

            entity.HasIndex(e => e.DepartamentId, "FK_Emploee_Departament_Id");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.DepartamentId)
                .HasColumnType("int(11)")
                .HasColumnName("Departament_Id");
            entity.Property(e => e.FullName)
                .HasMaxLength(255)
                .HasColumnName("Full_name");

            entity.HasOne(d => d.Departament).WithMany(p => p.Emploees)
                .HasForeignKey(d => d.DepartamentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Emploee_Departament_Id");
        });

        modelBuilder.Entity<GroupApplicationContact>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("GroupApplicationContact");

            entity.HasIndex(e => e.ApplicationId, "FK_GroupApplicationContact_Application_Id");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.ApplicationId)
                .HasColumnType("int(11)")
                .HasColumnName("Application_Id");
            entity.Property(e => e.ContactEmail)
                .HasMaxLength(255)
                .HasColumnName("Contact_email");
            entity.Property(e => e.ContactName)
                .HasMaxLength(255)
                .HasColumnName("Contact_name");
            entity.Property(e => e.ContactPhone)
                .HasMaxLength(255)
                .HasColumnName("Contact_phone");
            entity.Property(e => e.Organization).HasMaxLength(255);

            entity.HasOne(d => d.Application).WithMany(p => p.GroupApplicationContacts)
                .HasForeignKey(d => d.ApplicationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GroupApplicationContact_Application_Id");
        });

        modelBuilder.Entity<PersonalVisitor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("PersonalVisitor");

            entity.HasIndex(e => e.ApplicationId, "FK_PersonalVisitor_Application_Id");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.ApplicationId)
                .HasColumnType("int(11)")
                .HasColumnName("Application_Id");
            entity.Property(e => e.BirthDate).HasColumnName("Birth_date");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.FirstName)
                .HasMaxLength(255)
                .HasColumnName("First_name");
            entity.Property(e => e.LastName)
                .HasMaxLength(255)
                .HasColumnName("Last_name");
            entity.Property(e => e.Organization).HasMaxLength(255);
            entity.Property(e => e.PassportNumber)
                .HasMaxLength(255)
                .HasColumnName("Passport_number");
            entity.Property(e => e.PassportSeries)
                .HasMaxLength(255)
                .HasColumnName("Passport_series");
            entity.Property(e => e.Phone).HasMaxLength(255);

            entity.HasOne(d => d.Application).WithMany(p => p.PersonalVisitors)
                .HasForeignKey(d => d.ApplicationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PersonalVisitor_Application_Id");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Status");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Val).HasMaxLength(255);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
