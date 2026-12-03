using System.Globalization;
using HADIR.Data;
using HADIR.Models;
using Microsoft.EntityFrameworkCore;

namespace HADIR;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "HADIR - Sistem Absensi Console";

        try
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            MenuUtama(db);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Terjadi kesalahan saat menjalankan aplikasi:");
            Console.WriteLine(ex.Message);
            Console.WriteLine("Periksa konfigurasi database dan package EF Core SQLite.");
        }
    }

    // ========================= MENU UTAMA =========================

    private static void MenuUtama(AppDbContext db)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("============================================");
            Console.WriteLine("          HADIR ATTENDANCE SYSTEM           ");
            Console.WriteLine("============================================");
            Console.WriteLine("1. Manajemen Kelas");
            Console.WriteLine("2. Manajemen Siswa");
            Console.WriteLine("3. Manajemen Absensi");
            Console.WriteLine("4. Laporan Kehadiran");
            Console.WriteLine("0. Keluar");
            Console.WriteLine("--------------------------------------------");
            Console.Write("Pilih menu: ");

            switch (Console.ReadLine())
            {
                case "1": MenuKelas(db); break;
                case "2": MenuSiswa(db); break;
                case "3": MenuAbsensi(db); break;
                case "4": LaporanKehadiran(db); break;
                case "0": return;
                default: Pesan("Pilihan tidak valid."); break;
            }
        }
    }

    // ========================= MENU KELAS =========================

    private static void MenuKelas(AppDbContext db)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=============== MANAJEMEN KELAS ===============");
            Console.WriteLine("1. Tambah kelas");
            Console.WriteLine("2. Tampilkan semua kelas");
            Console.WriteLine("3. Ubah kelas");
            Console.WriteLine("4. Hapus kelas");
            Console.WriteLine("0. Kembali");
            Console.Write("Pilih menu: ");

            switch (Console.ReadLine())
            {
                case "1": TambahKelas(db); break;
                case "2": TampilkanKelas(db); break;
                case "3": UbahKelas(db); break;
                case "4": HapusKelas(db); break;
                case "0": return;
                default: Pesan("Pilihan tidak valid."); break;
            }
        }
    }

    private static void TambahKelas(AppDbContext db)
    {
        Console.Clear();
        Console.WriteLine("--- TAMBAH KELAS ---");
        string nama = BacaWajib("Nama kelas: ");

        if (db.Kelas.Any(k => k.NamaKelas.ToLower() == nama.ToLower()))
        {
            Pesan("Nama kelas tersebut sudah terdaftar.");
            return;
        }

        db.Kelas.Add(new Kelas { NamaKelas = nama });
        db.SaveChanges();
        Pesan("Kelas berhasil ditambahkan.");
    }

    private static void TampilkanKelas(AppDbContext db)
    {
        Console.Clear();
        Console.WriteLine("--- DAFTAR KELAS ---");

        var daftar = db.Kelas
            .AsNoTracking()
            .Include(k => k.DaftarSiswa)
            .OrderBy(k => k.NamaKelas)
            .ToList();

        if (daftar.Count == 0)
        {
            Console.WriteLine("Belum ada data kelas.");
        }
        else
        {
            Console.WriteLine($"{"ID",-5} {"Nama Kelas",-25} {"Jumlah Siswa",-15}");
            Console.WriteLine(new string('-', 48));
            foreach (var kelas in daftar)
            {
                Console.WriteLine($"{kelas.Id,-5} {kelas.NamaKelas,-25} {kelas.DaftarSiswa.Count,-15}");
            }
        }

        Jeda();
    }

    private static void UbahKelas(AppDbContext db)
    {
        Console.Clear();
        Console.WriteLine("--- UBAH KELAS ---");
        TampilkanKelasRingkas(db);
        int id = BacaAngka("Masukkan ID kelas: ");
        var kelas = db.Kelas.Find(id);

        if (kelas is null)
        {
            Pesan("Kelas tidak ditemukan.");
            return;
        }

        string namaBaru = BacaOpsional("Nama kelas baru", kelas.NamaKelas);
        bool duplikat = db.Kelas.Any(k => k.Id != id && k.NamaKelas.ToLower() == namaBaru.ToLower());
        if (duplikat)
        {
            Pesan("Nama kelas sudah digunakan kelas lain.");
            return;
        }

        kelas.NamaKelas = namaBaru;
        db.SaveChanges();
        Pesan("Data kelas berhasil diperbarui.");
    }

    private static void HapusKelas(AppDbContext db)
    {
        Console.Clear();
        Console.WriteLine("--- HAPUS KELAS ---");
        TampilkanKelasRingkas(db);
        int id = BacaAngka("Masukkan ID kelas: ");
        var kelas = db.Kelas
            .Include(k => k.DaftarSiswa)
            .FirstOrDefault(k => k.Id == id);

        if (kelas is null)
        {
            Pesan("Kelas tidak ditemukan.");
            return;
        }

        if (kelas.DaftarSiswa.Count > 0)
        {
            Pesan("Kelas tidak dapat dihapus karena masih memiliki siswa. Pindahkan siswa terlebih dahulu.");
            return;
        }

        if (!Konfirmasi($"Yakin ingin menghapus kelas {kelas.NamaKelas}? (y/n): "))
        {
            Pesan("Penghapusan dibatalkan.");
            return;
        }

        db.Kelas.Remove(kelas);
        db.SaveChanges();
        Pesan("Kelas berhasil dihapus.");
    }

    // ========================= MENU SISWA =========================

    private static void MenuSiswa(AppDbContext db)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=============== MANAJEMEN SISWA ===============");
            Console.WriteLine("1. Tambah siswa");
            Console.WriteLine("2. Tampilkan semua siswa");
            Console.WriteLine("3. Ubah siswa");
            Console.WriteLine("4. Hapus siswa");
            Console.WriteLine("0. Kembali");
            Console.Write("Pilih menu: ");

            switch (Console.ReadLine())
            {
                case "1": TambahSiswa(db); break;
                case "2": TampilkanSiswa(db); break;
                case "3": UbahSiswa(db); break;
                case "4": HapusSiswa(db); break;
                case "0": return;
                default: Pesan("Pilihan tidak valid."); break;
            }
        }
    }

    private static void TambahSiswa(AppDbContext db)
    {
        Console.Clear();
        Console.WriteLine("--- TAMBAH SISWA ---");

        if (!db.Kelas.Any())
        {
            Pesan("Belum ada kelas. Tambahkan kelas terlebih dahulu.");
            return;
        }

        string nis = BacaWajib("NIS: ");
        if (db.Siswa.Any(s => s.NIS == nis))
        {
            Pesan("NIS sudah terdaftar.");
            return;
        }

        string nama = BacaWajib("Nama siswa: ");
        TampilkanKelasRingkas(db);
        int kelasId = BacaAngka("Pilih ID kelas: ");
        var kelas = db.Kelas.Find(kelasId);

        if (kelas is null)
        {
            Pesan("ID kelas tidak ditemukan. Data siswa tidak disimpan.");
            return;
        }

        db.Siswa.Add(new Siswa
        {
            NIS = nis,
            Nama = nama,
            KelasId = kelasId
        });
        db.SaveChanges();
        Pesan("Siswa berhasil ditambahkan.");
    }

    private static void TampilkanSiswa(AppDbContext db)
    {
        Console.Clear();
        Console.WriteLine("--- DAFTAR SISWA ---");

        var daftar = db.Siswa
            .AsNoTracking()
            .Include(s => s.Kelas)
            .OrderBy(s => s.Nama)
            .ToList();

        if (daftar.Count == 0)
        {
            Console.WriteLine("Belum ada data siswa.");
        }
        else
        {
            Console.WriteLine($"{"ID",-5} {"NIS",-15} {"Nama",-25} {"Kelas",-15}");
            Console.WriteLine(new string('-', 65));
            foreach (var siswa in daftar)
            {
                Console.WriteLine($"{siswa.Id,-5} {siswa.NIS,-15} {siswa.Nama,-25} {siswa.Kelas?.NamaKelas ?? "-",-15}");
            }
        }

        Jeda();
    }

    private static void UbahSiswa(AppDbContext db)
    {
        Console.Clear();
        Console.WriteLine("--- UBAH SISWA ---");
        TampilkanSiswaRingkas(db);
        int id = BacaAngka("Masukkan ID siswa: ");
        var siswa = db.Siswa.Find(id);

        if (siswa is null)
        {
            Pesan("Siswa tidak ditemukan.");
            return;
        }

        string nisBaru = BacaOpsional("NIS baru", siswa.NIS);
        if (db.Siswa.Any(s => s.Id != id && s.NIS == nisBaru))
        {
            Pesan("NIS tersebut sudah digunakan siswa lain.");
            return;
        }

        string namaBaru = BacaOpsional("Nama baru", siswa.Nama);
        TampilkanKelasRingkas(db);
        int kelasIdBaru = BacaAngkaDefault("ID kelas baru (kosong = tetap)", siswa.KelasId);

        if (kelasIdBaru != siswa.KelasId && !db.Kelas.Any(k => k.Id == kelasIdBaru))
        {
            Pesan("Kelas tidak ditemukan. Perubahan dibatalkan.");
            return;
        }

        siswa.NIS = nisBaru;
        siswa.Nama = namaBaru;
        siswa.KelasId = kelasIdBaru;
        db.SaveChanges();
        Pesan("Data siswa berhasil diperbarui.");
    }

    private static void HapusSiswa(AppDbContext db)
    {
        Console.Clear();
        Console.WriteLine("--- HAPUS SISWA ---");
        TampilkanSiswaRingkas(db);
        int id = BacaAngka("Masukkan ID siswa: ");
        var siswa = db.Siswa
            .Include(s => s.RiwayatAbsensi)
            .FirstOrDefault(s => s.Id == id);

        if (siswa is null)
        {
            Pesan("Siswa tidak ditemukan.");
            return;
        }

        Console.WriteLine($"Siswa: {siswa.Nama}");
        Console.WriteLine($"Jumlah riwayat absensi yang ikut terhapus: {siswa.RiwayatAbsensi.Count}");
        if (!Konfirmasi("Lanjutkan penghapusan? (y/n): "))
        {
            Pesan("Penghapusan dibatalkan.");
            return;
        }

        // Relasi di AppDbContext mengatur agar riwayat absensi ikut terhapus.
        db.Siswa.Remove(siswa);
        db.SaveChanges();
        Pesan("Data siswa dan riwayat absensinya berhasil dihapus.");
    }

    // ========================= MENU ABSENSI =========================

    private static void MenuAbsensi(AppDbContext db)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=============== MANAJEMEN ABSENSI ===============");
            Console.WriteLine("1. Tambah absensi");
            Console.WriteLine("2. Tampilkan semua absensi");
            Console.WriteLine("3. Ubah absensi");
            Console.WriteLine("4. Hapus absensi");
            Console.WriteLine("0. Kembali");
            Console.Write("Pilih menu: ");

            switch (Console.ReadLine())
            {
                case "1": TambahAbsensi(db); break;
                case "2": TampilkanAbsensi(db); break;
                case "3": UbahAbsensi(db); break;
                case "4": HapusAbsensi(db); break;
                case "0": return;
                default: Pesan("Pilihan tidak valid."); break;
            }
        }
    }

    private static void TambahAbsensi(AppDbContext db)
    {
        Console.Clear();
        Console.WriteLine("--- TAMBAH ABSENSI ---");

        if (!db.Siswa.Any())
        {
            Pesan("Belum ada siswa. Tambahkan data siswa terlebih dahulu.");
            return;
        }

        TampilkanSiswaRingkas(db);
        int siswaId = BacaAngka("Pilih ID siswa: ");
        var siswa = db.Siswa.Find(siswaId);
        if (siswa is null)
        {
            Pesan("Siswa tidak ditemukan.");
            return;
        }

        DateTime tanggal = BacaTanggal("Tanggal (yyyy-MM-dd, kosong = hari ini): ", DateTime.Today);
        bool sudahAda = db.Absensi.Any(a => a.SiswaId == siswaId && a.Tanggal == tanggal);
        if (sudahAda)
        {
            Pesan("Siswa tersebut sudah memiliki catatan absensi pada tanggal itu.");
            return;
        }

        StatusKehadiran status = BacaStatus();
        Console.Write("Keterangan (opsional): ");
        string keterangan = Console.ReadLine()?.Trim() ?? string.Empty;

        db.Absensi.Add(new Absensi
        {
            SiswaId = siswaId,
            Tanggal = tanggal,
            Status = status,
            Keterangan = keterangan
        });
        db.SaveChanges();
        Pesan("Data absensi berhasil disimpan.");
    }

    private static void TampilkanAbsensi(AppDbContext db)
    {
        Console.Clear();
        Console.WriteLine("--- DAFTAR ABSENSI ---");
        var daftar = AmbilDaftarAbsensi(db).ToList();

        if (daftar.Count == 0)
        {
            Console.WriteLine("Belum ada data absensi.");
        }
        else
        {
            CetakTabelAbsensi(daftar);
        }

        Jeda();
    }

    private static void UbahAbsensi(AppDbContext db)
    {
        Console.Clear();
        Console.WriteLine("--- UBAH ABSENSI ---");
        var daftar = AmbilDaftarAbsensi(db).ToList();
        if (daftar.Count == 0)
        {
            Pesan("Belum ada data absensi.");
            return;
        }

        CetakTabelAbsensi(daftar);
        int id = BacaAngka("Masukkan ID absensi: ");
        var absensi = db.Absensi.Find(id);

        if (absensi is null)
        {
            Pesan("Data absensi tidak ditemukan.");
            return;
        }

        DateTime tanggalBaru = BacaTanggal("Tanggal baru (yyyy-MM-dd, kosong = tetap): ", absensi.Tanggal);
        bool duplikat = db.Absensi.Any(a =>
            a.Id != id && a.SiswaId == absensi.SiswaId && a.Tanggal == tanggalBaru);

        if (duplikat)
        {
            Pesan("Siswa sudah memiliki catatan absensi pada tanggal tersebut.");
            return;
        }

        StatusKehadiran statusBaru = BacaStatus(absensi.Status);
        string keteranganBaru = BacaOpsional("Keterangan baru", absensi.Keterangan);

        absensi.Tanggal = tanggalBaru;
        absensi.Status = statusBaru;
        absensi.Keterangan = keteranganBaru;
        db.SaveChanges();
        Pesan("Data absensi berhasil diperbarui.");
    }

    private static void HapusAbsensi(AppDbContext db)
    {
        Console.Clear();
        Console.WriteLine("--- HAPUS ABSENSI ---");
        var daftar = AmbilDaftarAbsensi(db).ToList();
        if (daftar.Count == 0)
        {
            Pesan("Belum ada data absensi.");
            return;
        }

        CetakTabelAbsensi(daftar);
        int id = BacaAngka("Masukkan ID absensi: ");
        var absensi = db.Absensi.Find(id);

        if (absensi is null)
        {
            Pesan("Data absensi tidak ditemukan.");
            return;
        }

        if (!Konfirmasi("Yakin ingin menghapus data absensi ini? (y/n): "))
        {
            Pesan("Penghapusan dibatalkan.");
            return;
        }

        db.Absensi.Remove(absensi);
        db.SaveChanges();
        Pesan("Data absensi berhasil dihapus.");
    }

    private static IQueryable<Absensi> AmbilDaftarAbsensi(AppDbContext db)
    {
        return db.Absensi
            .AsNoTracking()
            .Include(a => a.Siswa)
            .ThenInclude(s => s!.Kelas)
            .OrderByDescending(a => a.Tanggal)
            .ThenBy(a => a.Siswa!.Nama);
    }

    private static void CetakTabelAbsensi(List<Absensi> daftar)
    {
        Console.WriteLine($"{"ID",-5} {"Tanggal",-12} {"NIS",-15} {"Nama",-22} {"Kelas",-12} {"Status",-12}");
        Console.WriteLine(new string('-', 85));
        foreach (var a in daftar)
        {
            Console.WriteLine(
                $"{a.Id,-5} {a.Tanggal,-12:yyyy-MM-dd} {a.Siswa?.NIS ?? "-",-15} " +
                $"{a.Siswa?.Nama ?? "-",-22} {a.Siswa?.Kelas?.NamaKelas ?? "-",-12} {a.Status,-12}");
            if (!string.IsNullOrWhiteSpace(a.Keterangan))
            {
                Console.WriteLine($"      Keterangan: {a.Keterangan}");
            }
        }
    }

    // ========================= LAPORAN =========================

    private static void LaporanKehadiran(AppDbContext db)
    {
        Console.Clear();
        Console.WriteLine("=============== LAPORAN KEHADIRAN ===============");

        if (!db.Absensi.Any())
        {
            Pesan("Belum ada data absensi untuk direkap.");
            return;
        }

        Console.WriteLine("Daftar kelas:");
        TampilkanKelasRingkas(db);
        int kelasId = BacaAngkaDefault("ID kelas (0 = semua kelas)", 0);

        IQueryable<Absensi> query = db.Absensi
            .AsNoTracking()
            .Include(a => a.Siswa)
            .ThenInclude(s => s!.Kelas);

        if (kelasId != 0)
        {
            if (!db.Kelas.Any(k => k.Id == kelasId))
            {
                Pesan("Kelas tidak ditemukan.");
                return;
            }
            query = query.Where(a => a.Siswa!.KelasId == kelasId);
        }

        DateTime? dari = BacaTanggalOpsional("Tanggal mulai (yyyy-MM-dd, kosong = tanpa batas): ");
        DateTime? sampai = BacaTanggalOpsional("Tanggal akhir (yyyy-MM-dd, kosong = tanpa batas): ");

        if (dari.HasValue && sampai.HasValue && dari.Value > sampai.Value)
        {
            Pesan("Tanggal mulai tidak boleh melewati tanggal akhir.");
            return;
        }
        if (dari.HasValue) query = query.Where(a => a.Tanggal >= dari.Value);
        if (sampai.HasValue) query = query.Where(a => a.Tanggal <= sampai.Value);

        var data = query
            .OrderBy(a => a.Siswa!.Kelas!.NamaKelas)
            .ThenBy(a => a.Siswa!.Nama)
            .ThenBy(a => a.Tanggal)
            .ToList();

        if (data.Count == 0)
        {
            Pesan("Tidak ditemukan data pada filter tersebut.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Rentang: {(dari?.ToString("yyyy-MM-dd") ?? "awal data")} s.d. {(sampai?.ToString("yyyy-MM-dd") ?? "akhir data")}");
        Console.WriteLine($"{"NIS",-14} {"Nama",-22} {"Kelas",-12} {"Hadir",-7} {"Terlambat",-11} {"Izin",-6} {"Sakit",-7} {"Alpa",-6} {"% Hadir",-9}");
        Console.WriteLine(new string('-', 100));

        foreach (var grup in data.GroupBy(a => a.SiswaId))
        {
            var siswa = grup.First().Siswa!;
            int hadir = grup.Count(a => a.Status == StatusKehadiran.Hadir);
            int terlambat = grup.Count(a => a.Status == StatusKehadiran.Terlambat);
            int izin = grup.Count(a => a.Status == StatusKehadiran.Izin);
            int sakit = grup.Count(a => a.Status == StatusKehadiran.Sakit);
            int alpa = grup.Count(a => a.Status == StatusKehadiran.Alpa);

            // Contoh aturan: izin dan sakit dikecualikan dari penyebut.
            // Sesuaikan dengan kebijakan penghitungan rapor di sekolah.
            int hariWajibDihitung = hadir + terlambat + alpa;
            double persentase = hariWajibDihitung == 0
                ? 0
                : (double)(hadir + terlambat) / hariWajibDihitung * 100;

            Console.WriteLine(
                $"{siswa.NIS,-14} {siswa.Nama,-22} {siswa.Kelas?.NamaKelas ?? "-",-12} " +
                $"{hadir,-7} {terlambat,-11} {izin,-6} {sakit,-7} {alpa,-6} {persentase,8:F1}%");
        }

        Console.WriteLine();
        Console.WriteLine("Catatan: contoh persentase = (Hadir + Terlambat) / (Hadir + Terlambat + Alpa) x 100%.");
        Console.WriteLine("Izin dan Sakit ditampilkan terpisah dan tidak dianggap Alpa.");
        Jeda();
    }

    // ========================= HELPER =========================

    private static void TampilkanKelasRingkas(AppDbContext db)
    {
        var daftar = db.Kelas.AsNoTracking().OrderBy(k => k.NamaKelas).ToList();
        if (daftar.Count == 0)
        {
            Console.WriteLine("Belum ada kelas.");
            return;
        }

        Console.WriteLine("ID   Nama Kelas");
        Console.WriteLine("------------------------------");
        foreach (var kelas in daftar)
        {
            Console.WriteLine($"{kelas.Id,-4} {kelas.NamaKelas}");
        }
    }

    private static void TampilkanSiswaRingkas(AppDbContext db)
    {
        var daftar = db.Siswa.AsNoTracking().Include(s => s.Kelas).OrderBy(s => s.Nama).ToList();
        if (daftar.Count == 0)
        {
            Console.WriteLine("Belum ada siswa.");
            return;
        }

        Console.WriteLine($"{"ID",-5} {"NIS",-15} {"Nama",-25} {"Kelas",-15}");
        Console.WriteLine(new string('-', 65));
        foreach (var siswa in daftar)
        {
            Console.WriteLine($"{siswa.Id,-5} {siswa.NIS,-15} {siswa.Nama,-25} {siswa.Kelas?.NamaKelas ?? "-",-15}");
        }
    }

    private static string BacaWajib(string pesan)
    {
        while (true)
        {
            Console.Write(pesan);
            string nilai = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(nilai)) return nilai;
            Console.WriteLine("Input tidak boleh kosong.");
        }
    }

    private static string BacaOpsional(string label, string nilaiSaatIni)
    {
        Console.Write($"{label} [{nilaiSaatIni}]: ");
        string input = Console.ReadLine()?.Trim() ?? string.Empty;
        return string.IsNullOrWhiteSpace(input) ? nilaiSaatIni : input;
    }

    private static int BacaAngka(string pesan)
    {
        while (true)
        {
            Console.Write(pesan);
            if (int.TryParse(Console.ReadLine(), out int nilai) && nilai > 0) return nilai;
            Console.WriteLine("Masukkan angka yang valid (lebih dari 0).");
        }
    }

    private static int BacaAngkaDefault(string pesan, int nilaiDefault)
    {
        while (true)
        {
            Console.Write($"{pesan} [{nilaiDefault}]: ");
            string input = Console.ReadLine()?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(input)) return nilaiDefault;
            if (int.TryParse(input, out int nilai) && nilai >= 0) return nilai;
            Console.WriteLine("Masukkan angka 0 atau lebih.");
        }
    }

    private static DateTime BacaTanggal(string pesan, DateTime nilaiDefault)
    {
        while (true)
        {
            Console.Write(pesan);
            string input = Console.ReadLine()?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(input)) return nilaiDefault.Date;

            if (DateTime.TryParseExact(
                input,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime tanggal))
            {
                return tanggal.Date;
            }

            Console.WriteLine("Format tanggal salah. Contoh: 2026-11-17.");
        }
    }

    private static DateTime? BacaTanggalOpsional(string pesan)
    {
        while (true)
        {
            Console.Write(pesan);
            string input = Console.ReadLine()?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(input)) return null;

            if (DateTime.TryParseExact(
                input,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime tanggal))
            {
                return tanggal.Date;
            }

            Console.WriteLine("Format tanggal salah. Contoh: 2026-11-17.");
        }
    }

    private static StatusKehadiran BacaStatus(StatusKehadiran? statusSaatIni = null)
    {
        while (true)
        {
            Console.WriteLine("Status kehadiran:");
            Console.WriteLine("1. Hadir");
            Console.WriteLine("2. Terlambat");
            Console.WriteLine("3. Izin");
            Console.WriteLine("4. Sakit");
            Console.WriteLine("5. Alpa");
            Console.Write($"Pilih status{(statusSaatIni.HasValue ? $" [{(int)statusSaatIni.Value}]" : string.Empty)}: ");
            string input = Console.ReadLine()?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(input) && statusSaatIni.HasValue)
                return statusSaatIni.Value;

            if (int.TryParse(input, out int pilihan) &&
                Enum.IsDefined(typeof(StatusKehadiran), pilihan))
            {
                return (StatusKehadiran)pilihan;
            }

            Console.WriteLine("Pilihan status tidak valid.");
        }
    }

    private static bool Konfirmasi(string pesan)
    {
        Console.Write(pesan);
        string jawaban = Console.ReadLine()?.Trim().ToLowerInvariant() ?? string.Empty;
        return jawaban == "y" || jawaban == "ya";
    }

    private static void Pesan(string pesan)
    {
        Console.WriteLine();
        Console.WriteLine(pesan);
        Jeda();
    }

    private static void Jeda()
    {
        Console.WriteLine();
        Console.Write("Tekan Enter untuk melanjutkan...");
        Console.ReadLine();
    }
}
