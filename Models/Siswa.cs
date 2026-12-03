namespace HADIR.Models;

public class Siswa
{
    public int Id { get; set; }
    public string NIS { get; set; } = string.Empty;
    public string Nama { get; set; } = string.Empty;

    public int KelasId { get; set; }
    public Kelas? Kelas { get; set; }

    public List<Absensi> RiwayatAbsensi { get; set; } = new();
}
