using System;
using System.Collections.Generic;

public abstract class Barang
{
    public string Kode { get; private set; }
    public string Nama { get; set; }
    private int stok;
    public int Stok { get { return stok; } protected set { stok = value; } }

    protected Barang(string kode, string nama, int stok)
    {
        Kode = kode;
        Nama = nama;
        this.stok = stok;
    }

    public abstract void Masuk(int jumlah);
    public abstract void Keluar(int jumlah);
    public void ViewInfo() => Console.WriteLine($"Kode: {Kode}, Nama: {Nama}, Stok: {Stok}");
}

public class BarangUmum : Barang
{
    public BarangUmum(string kode, string nama, int stok) : base(kode, nama, stok) { }
    public override void Masuk(int jumlah) { if (jumlah > 0) Stok += jumlah; }
    public override void Keluar(int jumlah) { if (jumlah > 0 && jumlah <= Stok) Stok -= jumlah; }
}

public class BarangMudahPecah : Barang
{
    public BarangMudahPecah(string kode, string nama, int stok) : base(kode, nama, stok) { }
    public override void Masuk(int jumlah) { if (jumlah > 0) Stok += jumlah; }
    public override void Keluar(int jumlah) { if (jumlah > 0 && jumlah <= Stok && jumlah <= 10) Stok -= jumlah; }
}

public class Transaksi
{
    public string KodeBarang { get; set; }
    public string Tipe { get; set; }
    public int Jumlah { get; set; }
    public Transaksi(string kodeBarang, string tipe, int jumlah)
    {
        KodeBarang = kodeBarang;
        Tipe = tipe;
        Jumlah = jumlah;
    }
    public void ViewInfo() => Console.WriteLine($"{KodeBarang} {Tipe} {Jumlah}");
}

public class Warehouse
{
    private List<Barang> barangList = new List<Barang>();
    private List<Transaksi> riwayat = new List<Transaksi>();

    public void AddBarang()
    {
        Console.Write("Kode: ");
        string kode = Console.ReadLine();
        if (barangList.Any(b => b.Kode == kode)) { Console.WriteLine("Kode ada."); return; }
        Console.Write("Nama: ");
        string nama = Console.ReadLine();
        Console.Write("Stok: ");
        int stok = int.Parse(Console.ReadLine());
        Console.Write("Jenis (1:Umum, 2:Pecah): ");
        int jenis = int.Parse(Console.ReadLine());
        Barang barang = jenis == 1 ? new BarangUmum(kode, nama, stok) : new BarangMudahPecah(kode, nama, stok);
        barangList.Add(barang);
        Console.WriteLine("Ditambahkan.");
    }

    public void EditBarang()
    {
        Console.Write("Kode: ");
        string kode = Console.ReadLine();
        Barang barang = barangList.FirstOrDefault(b => b.Kode == kode);
        if (barang == null) { Console.WriteLine("Tidak ditemukan."); return; }
        Console.Write("Nama baru: ");
        barang.Nama = Console.ReadLine();
        Console.WriteLine("Diubah.");
    }

    public void LihatBarang()
    {
        Console.Write("Kode: ");
        string kode = Console.ReadLine();
        Barang barang = barangList.FirstOrDefault(b => b.Kode == kode);
        if (barang == null) { Console.WriteLine("Tidak ditemukan."); return; }
        barang.ViewInfo();
    }

    public void LakukanTransaksi()
    {
        Console.Write("Kode: ");
        string kode = Console.ReadLine();
        Barang barang = barangList.FirstOrDefault(b => b.Kode == kode);
        if (barang == null) { Console.WriteLine("Tidak ditemukan."); return; }
        Console.Write("Tipe (IN/OUT): ");
        string tipe = Console.ReadLine().ToUpper();
        Console.Write("Jumlah: ");
        int jumlah = int.Parse(Console.ReadLine());
        if (tipe == "IN") barang.Masuk(jumlah);
        else if (tipe == "OUT") barang.Keluar(jumlah);
        riwayat.Add(new Transaksi(kode, tipe, jumlah));
        Console.WriteLine("Transaksi berhasil.");
    }

    public void LihatRiwayat() { foreach (var t in riwayat) t.ViewInfo(); }
    public void LihatStok()
    {
        foreach (var b in barangList) b.ViewInfo();
        Console.WriteLine($"Total Barang: {barangList.Count}, Total Stok: {barangList.Sum(b => b.Stok)}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Warehouse warehouse = new Warehouse();
        Console.WriteLine("=== Sistem Manajemen Warehouse ===");
        while (true)
        {
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. Tambah Barang");
            Console.WriteLine("2. Edit Barang");
            Console.WriteLine("3. Lihat Barang");
            Console.WriteLine("4. Transaksi");
            Console.WriteLine("5. Riwayat");
            Console.WriteLine("6. Stok Barang");
            Console.WriteLine("7. Keluar");
            Console.Write("Pilih: ");
            int pilihan = int.Parse(Console.ReadLine());
            switch (pilihan)
            {
                case 1: warehouse.AddBarang(); break;
                case 2: warehouse.EditBarang(); break;
                case 3: warehouse.LihatBarang(); break;
                case 4: warehouse.LakukanTransaksi(); break;
                case 5: warehouse.LihatRiwayat(); break;
                case 6: warehouse.LihatStok(); break;
                case 7: return;
            }
        }
    }
}
