# HADIR Console - CRUD SQLite

Console App C# untuk latihan Entity Framework Core dengan SQLite.

## Kebutuhan
- .NET 8 SDK
- Package `Microsoft.EntityFrameworkCore.Sqlite` versi 8.0.0 (sudah dicantumkan di csproj)

## Menjalankan
Dari folder `HADIR`:

```bash
dotnet restore
dotnet run
```

Database `hadir.db` dibuat otomatis di folder kerja ketika aplikasi dijalankan pertama kali.

## Fitur
- CRUD Kelas
- CRUD Siswa
- CRUD Absensi
- Laporan kehadiran per siswa dengan filter kelas dan rentang tanggal

## Relasi
- Satu Kelas memiliki banyak Siswa.
- Satu Siswa memiliki banyak Absensi.
- Satu siswa hanya dapat memiliki satu catatan absensi per tanggal.
- Menghapus siswa akan menghapus catatan absensinya (cascade).
- Kelas tidak dapat dihapus selama masih memiliki siswa.

## Catatan persentase
Contoh persentase pada laporan menggunakan `(Hadir + Terlambat) / (Hadir + Terlambat + Alpa) * 100`.
Izin dan Sakit ditampilkan terpisah dan dikecualikan dari penyebut. Sesuaikan rumus dengan kebijakan sekolah.
