class TiketBioskop
{
    private string namaPenonton { get; set; }
    private int idBooking { get; set; }
    private string judulFilm { get; set; }

    public TiketBioskop (string Nama, int Id, string Judul)
    {
        this.namaPenonton = Nama;
        this.idBooking = Id;
        this.judulFilm = Judul;
    }

    public virtual void tampilkaninfo()
    {
        Console.WriteLine($"Nama            : {namaPenonton}");
        Console.WriteLine($"Id              : {idBooking}");
        Console.WriteLine($"Judul           : {judulFilm}");
    }
}

class TiketLeguler : TiketBioskop
{
    private int HargaTiket;
    private int jumlahTiket;

    public TiketLeguler(string Nama, int Id, string Judul, int harga, int jumlahtiket) : base(Nama, Id, Judul) 
    {
        this.HargaTiket = harga;
        this.jumlahTiket = jumlahtiket;
    }

    public virtual void hitungTotalHargatiketleguler()
    {
        Console.WriteLine($" total = {jumlahTiket} * {HargaTiket}");
    }
}

class TiketPremiere : TiketBioskop
{
    private int hargatiket;
    private int biayaLounge;
    private int jumlahTiket;

    public TiketPremiere(string Nama, int Id, string Judul, int Hargapremier, int Biayalounge, int JumlahTiket) : base(Nama, Id, Judul)
    {
        this.hargatiket = Hargapremier;
        this.biayaLounge = Biayalounge;
        this.jumlahTiket = JumlahTiket;
    }

    public virtual void hitungTotalHargatiketpremier()
    {
        Console.WriteLine($" total = {jumlahTiket} * {hargatiket} + {biayaLounge}");
    }
}

class program
{
    static void Main(string[] args)
    {
        TiketLeguler tiketle1 = new TiketLeguler("romy", 2345, "batman", 25000, 15000, 30000);

        tiketle1.hitungTotalHargatiketleguler();
    }
}