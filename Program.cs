int jumlahItem;

decimal hargaItem, diskon, totalBayar;

static decimal hitungDiskon(int jml_item)
{
    if (jml_item == 5) return 5000m;
    else if (jml_item == 10) return 75000m;
    else return 0;
}

static decimal hitungtotal(int jml_item, decimal hrg_item, decimal diskon_item)
{
    return jml_item * hrg_item - diskon_item;
}

Console.Write("masukan jumlah item: ");
jumlahItem = int.Parse(Console.ReadLine());

Console.Write("masukkan harga per item: Rp ");
hargaItem = decimal.Parse(Console.ReadLine());

diskon = hitungDiskon(jumlahItem);

totalBayar = hitungtotal(jumlahItem,hargaItem, diskon);

Console.WriteLine($"total yang harus dibayar adalah Rp {totalBayar}");