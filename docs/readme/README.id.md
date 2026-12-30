# Converter — Panduan Bahasa Indonesia

Converter adalah aplikasi desktop sumber terbuka untuk mengonversi file secara lokal. Nama yang tampil kepada pengguna, antarmuka utama, penginstal, dan catatan versi menggunakan merek **Converter** serta Bahasa Indonesia sebagai bahasa awal.

Converter merupakan pengembangan turunan dari proyek [Filee](https://github.com/KnifeLemon/Filee) karya Myeonggu Kim dan para kontributornya. Lisensi MIT, atribusi pembuat proyek asal, dan pemberitahuan lisensi komponen pihak ketiga tetap disertakan.

## Fitur

- Konversi gambar, dokumen, spreadsheet, presentasi, PDF, audio, video, subtitle, arsip, e-book, font, CAD, model 3D, data, dan format geospasial.
- Menu konversi berbentuk lingkaran yang muncul di dekat kursor saat file diseret.
- Konversi banyak file, antrean pekerjaan, preset, riwayat, dan folder pantauan.
- Pemrosesan file lokal tanpa mengunggah file lokal ke layanan cloud.
- Beberapa format lanjutan memerlukan mesin eksternal opsional seperti FFmpeg, LibreOffice, calibre, Ghostscript, atau Pandoc.

## Instalasi

Rilis tersedia melalui [GitHub Releases](https://github.com/Rulzz77/Filee/releases).

**Versi 1.0.0 telah dipublikasikan.** Unduh installer Windows x64 (`Converter-1.0.0-win-Setup.exe`) atau paket portable (`Converter-1.0.0-win-Portable.zip`) melalui [halaman rilis 1.0.0](https://github.com/Rulzz77/Filee/releases/tag/v1.0.0). Nama executable internal pada rilis transisi ini masih dapat memuat nama lama untuk menjaga kompatibilitas, tetapi nama aplikasi yang ditampilkan adalah Converter.

## Menjalankan dari sumber

Persyaratan: .NET 10 SDK.

```powershell
git clone https://github.com/Rulzz77/Filee.git Converter
cd Converter
dotnet restore
dotnet run --project src/Filee.App
```

Menjalankan tes:

```powershell
dotnet test Filee.slnx
```

## Sistem operasi

Converter hanya menyediakan paket resmi untuk **Windows 10/11 64-bit (x64)**. Paket dan installer Linux, macOS, serta Windows ARM64 tidak lagi diterbitkan.

## Catatan kompatibilitas

Untuk mengurangi risiko kerusakan pada komponen yang masih digunakan bersama, beberapa nama internal tetap dipertahankan pada tahap rebranding pertama, termasuk nama solution, assembly, executable, jalur data, serta perintah CLI lama. Nilai-nilai internal tersebut berbeda dari nama produk yang tampil kepada pengguna.

Galeri preset komunitas masih menggunakan sumber indeks eksternal dari proyek asal. Tautan donasi dan situs milik pengembang asal sudah tidak ditawarkan sebagai tautan dukungan Converter.

## Privasi

Konversi file lokal dilakukan di perangkat Anda. File lokal tidak dikirim ke server Converter. Fitur yang mengambil tautan dari browser atau memasang mesin konversi tambahan dapat mengakses jaringan sesuai tindakan yang Anda pilih.

## Lisensi dan atribusi

Kode mengikuti lisensi MIT dari proyek sumber. Hak cipta, atribusi pembuat asal, dan lisensi komponen pihak ketiga tetap dicantumkan dalam [LICENSE](../../LICENSE) dan [THIRD-PARTY-NOTICES.md](../../THIRD-PARTY-NOTICES.md).
