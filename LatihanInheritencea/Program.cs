using System.Globalization;

Siswa siswa0bj = new Siswa("Bias", "bias@gmail.com", "12345", "siswa", "XPG3");
Guru guru0bj = new Guru("Damiasa", "damiasa@gmail.com", "67890", "guru", "Matematika");

siswa0bj.TampilkanInfo();
siswa0bj.SubmitTugas("Bias", "XPG3"); siswa0bj.TampilkanInfo();
guru0bj.NilaiTugas();


public class User
{
    public string nama;
    public string email;
    public string password;
    public string role;

    public User(string nama, string email, string password, string role)
    {
        this.nama = nama;
        this.email = email;
        this.password = password;
        this.role = role;
    }


    public void TampilkanInfo()
    {
        Console.WriteLine($"Nama: {nama} | Role: {role}");
    }
}

class Siswa : User
{
    public string ClassName;

    public Siswa(string nama, string email, string password, string role, string className)
        : base(nama, email, password, role)
    {
        ClassName = className;
    }

    public void SubmitTugas(string nama, string className)
    {
        Console.WriteLine($"{nama} dari kelas {className} sudah mengumpulkan tugas");
    }
}
class Guru : User
{
    public string Mapel;

    public Guru(string nama, string email, string password, string role, string mapel) : base(nama, email, password, role)
    {
        Mapel = mapel;
    }
    
    public void NilaiTugas()
    {
        Console.WriteLine($"Guru {nama} telah menilai semua tugas {Mapel}");
    }
}
