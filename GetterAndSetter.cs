/*
    
    Aplikasi ini akan mempraktekkan penggunaan class
    dan juga setter dan getter dalam setiap atribut 
    dari class Anak.
    Jumlah anak default adalah 1.

    Format DOB adalah DDMMYYYY. Sehingga ketika data
    dimasukkan tidak sesuai dengan format akan
    mengeluarkan error message. Hal ini berlaku untuk
    semua input yang ada.
*/
using System;
// Menggunakan Globalization untuk fungsi CultureInfo dan DateTimeStyles
using System.Globalization;

// Deklarasi dari class Anak
// Kelas Orang dihapus dan logikanya diintegrasikan ke dalam kelas Anak
class Anak
{
    public string Nama { get; set; } = "";
    public string JenisKelamin { get; set; } = "";
    
    // Inisialisasi default untuk DateTime
    public DateTime TanggalLahir { get; set; } = DateTime.MinValue;

    // Properti Usia, mengekstrak umur dari TanggalLahir
    public int Usia
    {
        get
        {
            var today = DateTime.Today;
            int umur = today.Year - TanggalLahir.Year;
            
            // Koreksi untuk memastikan ulang tahun tahun ini sudah lewat atau belum
            if (TanggalLahir.Date > today.AddYears(-umur))
            {
                umur--;
            }
            return umur < 0 ? 0 : umur; // Menghindari umur negatif
        }
    }

    // Properti KategoriUsia dipindahkan ke sini dari kelas Orang
    public string KategoriUsia
    {
        get
        {
            if (Usia < 3) return "Batita";      // Di bawah Tiga Tahun
            else if (Usia < 5) return "Balita"; // Di bawah Lima Tahun
            else if (Usia < 12) return "Anak-Anak";
            else if (Usia < 17) return "Remaja";
            else return "Dewasa";                // Kondisi untuk usia 17 tahun ke atas
        }
    }
}

class Program
{
    static void Main()
    {
        // Perbaikan typo dari 'Constole' menjadi 'Console'
        Console.Write("Masukkan jumlah Anak: ");
        
        // Menggunakan fungsi tambahan untuk memastikan
        // bahwa yang dimasukkan adalah integer > 0
        int n = BacaJumlahAnak(1);
        var daftarAnak = new Anak[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\n--- Data Anak ke-{i + 1} ---");
            daftarAnak[i] = new Anak
            {
                Nama = BacaInputString("Nama: "),
                JenisKelamin = BacaJenisKelamin("Jenis Kelamin (L/P): "),
                TanggalLahir = BacaTanggalLahir("Tanggal Lahir (DDMMYYYY): ")
            };
        }

        // --- Hasil ---
        Console.WriteLine("\n--- HASIL DATA ANAK ---");
        Console.WriteLine("No. | Nama                | Usia | Jenis Kelamin | Kategori Usia");
        Console.WriteLine("----|---------------------|------|---------------|-----------------");
        
        for (int i = 0; i < n; i++)
        {
            // Perbaikan logika formatting dan pemanggilan properti
            string no = (i + 1).ToString().PadRight(3);
            string nama = daftarAnak[i].Nama.PadRight(19);
            string usia = daftarAnak[i].Usia.ToString().PadLeft(4);
            string jk = daftarAnak[i].JenisKelamin.PadRight(13);
            
            // Perbaikan cara mengakses KategoriUsia
            Console.WriteLine($"{no} | {nama} | {usia} | {jk} | {daftarAnak[i].KategoriUsia}");
        }
    }

    static int BacaJumlahAnak(int nilaiDefault)
    {
        string? input = Console.ReadLine();
        try
        {
            // Perbaikan typo dari 'IsNullOWhiteSpace' menjadi 'IsNullOrWhiteSpace'
            if (string.IsNullOrWhiteSpace(input)) return nilaiDefault;
            
            int jumlah = int.Parse(input);
            return jumlah > 0 ? jumlah : nilaiDefault;
        }
        catch
        {
            Console.WriteLine($"Input bukan Angka valid! Dipakai nilai Default: {nilaiDefault}");
            return nilaiDefault;
        }
    }

    static string BacaInputString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            
            // Perbaikan typo dari 'IsNullOWhiteSpace' menjadi 'IsNullOrWhiteSpace'
            if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
            
            Console.WriteLine("Input tidak boleh kosong!");
        }
    }

    static DateTime BacaTanggalLahir(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine(); // Input dipindahkan ke dalam loop
            try
            {
                // Menggunakan ParseExact untuk format yang spesifik
                var dt = DateTime.ParseExact(input ?? "", "ddMMyyyy", CultureInfo.InvariantCulture);
                
                if (dt > DateTime.Today)
                {
                    // Melempar exception baru agar lebih jelas
                    throw new ArgumentException("Tanggal lahir tidak boleh di masa depan.");
                }
                return dt;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Format tanggal tidak valid! {ex.Message}");
                Console.WriteLine("Contoh valid: 24092000. Silakan coba lagi.");
            }
        }
    }

    static string BacaJenisKelamin(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            try
            {
                // Perbaikan typo dari 'IsNullOWhiteSpace' menjadi 'IsNullOrWhiteSpace'
                if (string.IsNullOrWhiteSpace(input))
                {
                    throw new Exception("Input tidak boleh kosong!");
                }
                
                string pilihan = input.Trim().ToUpperInvariant();
                if (pilihan == "L") return "Laki-laki";
                if (pilihan == "P") return "Perempuan";

                throw new Exception("Input harus 'L' atau 'P'!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Input tidak valid: {ex.Message} Silakan coba lagi.");
            }
        }
    }
}