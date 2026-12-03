using HADIR.Models;
using Microsoft.EntityFrameworkCore;

namespace HADIR.Data;

public class AppDbContext : DbContext
{
    public DbSet<Kelas> Kelas => Set<Kelas>();
    public DbSet<Siswa> Siswa => Set<Siswa>();
    public DbSet<Absensi> Absensi => Set<Absensi>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // File database akan dibuat di folder kerja saat aplikasi dijalankan.
            optionsBuilder.UseSqlite("Data Source=hadir.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kelas>(entity =>
        {
            entity.HasKey(k => k.Id);
            entity.Property(k => k.NamaKelas)
                .IsRequired()
                .HasMaxLength(50);
            entity.HasIndex(k => k.NamaKelas).IsUnique();

            entity.HasMany(k => k.DaftarSiswa)
                .WithOne(s => s.Kelas)
                .HasForeignKey(s => s.KelasId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Siswa>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.NIS)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(s => s.Nama)
                .IsRequired()
                .HasMaxLength(100);
            entity.HasIndex(s => s.NIS).IsUnique();

            entity.HasMany(s => s.RiwayatAbsensi)
                .WithOne(a => a.Siswa)
                .HasForeignKey(a => a.SiswaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Absensi>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Status)
                .HasConversion<string>()
                .HasMaxLength(20);
            entity.Property(a => a.Keterangan)
                .HasMaxLength(250);

            // Satu siswa hanya boleh memiliki satu catatan absensi per tanggal.
            entity.HasIndex(a => new { a.SiswaId, a.Tanggal }).IsUnique();
        });
    }
}
