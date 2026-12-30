# Converter

Converter adalah aplikasi desktop sumber terbuka untuk mengonversi berbagai jenis file secara lokal. Seret file, pilih format tujuan, lalu Converter menangani proses konversinya.

> Converter merupakan pengembangan turunan dari proyek sumber terbuka [Filee](https://github.com/KnifeLemon/Filee) karya Myeonggu Kim dan para kontributornya. Lisensi MIT, atribusi pembuat asal, serta pemberitahuan komponen pihak ketiga tetap dipertahankan.

<!-- sponsors: src/Filee.App/Assets/Sponsors/sponsors.json -->

## Fitur utama

- Mengonversi gambar, PDF, dokumen, spreadsheet, presentasi, audio, video, arsip, e-book, font, CAD, model 3D, data, dan format geospasial.
- Pemrosesan file dilakukan di komputer; file lokal tidak perlu diunggah ke layanan cloud.
- Mendukung konversi banyak file dan preset.
- Ditujukan khusus untuk Windows 10/11 64-bit (x64).
- Antarmuka baru menggunakan Bahasa Indonesia sebagai bahasa awal.

Daftar format dan panduan penggunaan lebih lengkap tersedia di [panduan Bahasa Indonesia](docs/readme/README.id.md). Pengelola dapat membaca [panduan penandatanganan dan penerbitan rilis](docs/RELEASING.md).

## Unduh

Paket Converter diterbitkan melalui [GitHub Releases](https://github.com/Rulzz77/Filee/releases).

Unduh versi terbaru dari [halaman GitHub Releases](https://github.com/Rulzz77/Filee/releases). Pilih `Converter-<versi>-win-Setup.exe` untuk memasang aplikasi atau `Converter-<versi>-win-Portable.zip` untuk menjalankan versi portable.

## Menjalankan dari sumber

Persyaratan: .NET 10 SDK.

```powershell
git clone https://github.com/Rulzz77/Filee.git Converter
cd Converter
dotnet restore
dotnet run --project src/Filee.App
```

Menjalankan pengujian:

```powershell
dotnet test Filee.slnx
```

## Nama internal dan kompatibilitas

Nama produk yang ditampilkan kepada pengguna adalah **Converter**. Untuk menjaga kompatibilitas selama transisi pertama, beberapa nama teknis internal masih memakai nama proyek asal, termasuk nama solution, assembly, executable, direktori data, serta perintah CLI lama. Nama-nama internal tersebut tidak mengubah identitas aplikasi yang terlihat pengguna.

## Lisensi dan atribusi

Proyek ini mengikuti lisensi MIT dari proyek sumber. Hak cipta, atribusi pembuat asal, dan lisensi setiap komponen pihak ketiga tetap dicantumkan dalam [LICENSE](LICENSE) dan [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
