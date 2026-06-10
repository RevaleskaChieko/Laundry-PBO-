using System;
using System.Collections.Generic;

abstract class PesananLaundry
{
    private string namaPelanggan;
    private string idNota;
    private string jenisPakaian;

    public string NamaPelanggan
    {
        get { return namaPelanggan; }
        set { namaPelanggan = value; }
    }

    public string IdNota
    {
        get { return idNota; }
        set { idNota = value; }
    }

    public string JenisPakaian
    {
        get { return jenisPakaian; }
        set { jenisPakaian = value; }
    }

    public PesananLaundry(string namaPelanggan, string idNota, string jenisPakaian)
    {
        this.namaPelanggan = namaPelanggan;
        this.idNota = idNota;
        this.jenisPakaian = jenisPakaian;
    }

    public abstract double HitungTotalNota();

    public void TampilInfo()
    {
        Console.WriteLine($"Pelanggan: {namaPelanggan} | Nota: {idNota} | Pakaian: {jenisPakaian}");
    }
}

class LaundryExpress : PesananLaundry
{
    public double BeratKg { get; set; }
    public double TarifPerKg { get; set; }
    public double BiayaSurcharge { get; set; }

    public LaundryExpress(string namaPelanggan, string idNota, string jenisPakaian,
                          double beratKg, double tarifPerKg, double biayaSurcharge)
        : base(namaPelanggan, idNota, jenisPakaian)
    {
        BeratKg = beratKg;
        TarifPerKg = tarifPerKg;
        BiayaSurcharge = biayaSurcharge;
    }

    public override double HitungTotalNota()
    {
        return (BeratKg * TarifPerKg) + BiayaSurcharge;
    }
}

class RiwayatLaundry
{
    public string JenisPaket { get; set; }
    public double BeratKg { get; set; }
    public string TanggalMasuk { get; set; }

    public RiwayatLaundry(string jenisPaket, double beratKg, string tanggalMasuk)
    {
        JenisPaket = jenisPaket;
        BeratKg = beratKg;
        TanggalMasuk = tanggalMasuk;
    }

    public void CetakRiwayat()
    {
        Console.WriteLine($"1. {JenisPaket} | {BeratKg.ToString().Replace(".", ",")} Kg | {TanggalMasuk}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        LaundryExpress laundry = new LaundryExpress(
            "Tari",
            "L007",
            "Selimut",
            3.5,
            10000,
            4500
        );

        RiwayatLaundry riwayat = new RiwayatLaundry(
            "Express",
            3.5,
            "16-10-2025"
        );

        laundry.TampilInfo();
        Console.WriteLine($"Total Nota: Rp {laundry.HitungTotalNota()}");
        riwayat.CetakRiwayat();
    }
}