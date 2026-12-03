namespace HADIR.Models;

public class Absensi
{
    public int Id { get; set; }

    public int SiswaId { get; set; }
    public Siswa? Siswa { get; set; }

    public DateTime Tanggal { get; set; }
    public StatusKehadiran Status { get; set; }
    public string Keterangan { get; set; } = string.Empty;
}
