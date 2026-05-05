using System;

class Item
{
    public string judul;
    public int tahun;

    public virtual void Deskripsi()
    {
        Console.WriteLine("Berikut adalah beberapa item koleksi perpustakaan yang dapat dipinjam");
    }

    public virtual void InfoItem()
    {
        Console.WriteLine("Judul: " + judul);
        Console.WriteLine("Tahun: " + tahun);
    }
}

class Buku : Item
{
    public string penulis;

    public void CekPenulis()
    {
        Console.WriteLine("Penulis: " + penulis);
    }
    public override void InfoItem()
    {
        Console.WriteLine("Judul: " + judul);
        Console.WriteLine("Tahun: " + tahun);
    }
    public override void Deskripsi()
    {
        Console.WriteLine("Buku ini tersedia dan dapat di pinjam");
    }
}

class Majalah : Item
{
    public string edisi;

    public void InfoEdisi()
    {
        Console.WriteLine("Edisi: " + edisi);
    }

    public override void Deskripsi()
    {
        Console.WriteLine("Majalah ini tersedia dan dapat di pinjam");
    }
}
class Novel : Buku
{
    public void BacaSinopsis()
    {
        Console.WriteLine("Menampilkan sinopsis novel...");
    }

    public override void Deskripsi()
    {
        Console.WriteLine("Novel ini tersedia dan dapat di pinjam");
    }
}
class Komik : Buku
{
    public void TampilkanIlustrasi()
    {
        Console.WriteLine("Menampilkan ilustrasi komik...");
    }

    public override void Deskripsi()
    {
        Console.WriteLine("Komik ini tersedia dan dapat di pinjam");
    }
}
class MajalahAnak : Majalah
{
    public void KategoriAnak()
    {
        Console.WriteLine("Kategori: Majalah Anak");
    }

    public override void Deskripsi()
    {
        Console.WriteLine("Majalah ini tersedia untuk anak usia 0-16 tahun dan dapat di pinjam");
    }
}
class MajalahTeknologi : Majalah
{
    public void TopikTeknologi()
    {
        Console.WriteLine("Topik: Teknologi");
    }

    public override void Deskripsi()
    {
        Console.WriteLine("Majalah berisi topik teknologi");
    }
}

class Perpustakaan
{
    public List<Item> koleksi = new List<Item>();

    public void TambahItem(Item item)
    {
        koleksi.Add(item);
    }
    public void TambahItem(string judul, int tahun)
    {
        Item item = new Item();
        item.judul = judul;
        item.tahun = tahun;
        koleksi.Add(item);
    }

    public void DaftarItem()
    {
        foreach (Item item in koleksi)
        {
            item.InfoItem();
            if (item.GetType() != typeof(Item))
            {
                item.Deskripsi();
            }

            if (item is Buku b)
                b.CekPenulis();

            if (item is Novel n)
                n.BacaSinopsis();

            if (item is Komik k)
                k.TampilkanIlustrasi();

            if (item is MajalahAnak ma)
                ma.KategoriAnak();

            if (item is MajalahTeknologi mt)
                mt.TopikTeknologi();

            Console.WriteLine();
        }
    }
}
class Program
{
    static void Main()
    {
        Perpustakaan p = new Perpustakaan();

        Item i = new Item();

        Buku b = new Buku();
        b.judul = "Pemrograman C#";
        b.tahun = 2020;
        b.penulis = "John Doe";

        Novel n = new Novel();
        n.judul = "Laskar Pelangi";
        n.tahun = 2005;
        n.penulis = "Andrea Hirata";

        MajalahAnak ma = new MajalahAnak();
        ma.judul = "Majalah Bobo";
        ma.tahun = 2026;
        ma.edisi = "Edisi 73";

        MajalahTeknologi mt = new MajalahTeknologi();
        mt.judul = "KomdigiNext";
        mt.tahun = 2026;
        mt.edisi = "Edisi 04";

        Komik k = new Komik();
        k.judul = "Naruto";
        k.tahun = 2000;
        k.penulis = "Masashi Kishimoto";

        i.Deskripsi();
        Console.WriteLine();

        p.TambahItem(b);
        p.TambahItem(n);
        p.TambahItem(k);
        p.TambahItem(ma);
        p.TambahItem(mt);

        p.TambahItem("Algoritma Dasar", 2023);

        p.DaftarItem();

        Item item = new Komik();
        //Console.WriteLine("Melakukan test untuk soal nomor 5");
        //Console.WriteLine("Buatlah variabel bertipe Item, lalu isi dengan objek Komik. Jalankan method Deskripsi()");

        item.Deskripsi();

        //Console.WriteLine("Yang muncul hanya deskripsi dari komik");
    }
}

