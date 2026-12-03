namespace HADIR.Models;

public class Kelas
{
    public int Id { get; set; }
    public string NamaKelas { get; set; } = string.Empty;

    public List<Siswa> DaftarSiswa { get; set; } = new();
}
