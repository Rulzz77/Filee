# Panduan rilis Converter

Paket resmi Converter ditujukan untuk Windows 10/11 x64. Proses rilis pribadi tidak memerlukan PowerShell 7 di PC pengelola, private key, public key, atau GitHub Actions Secrets tambahan.

## Isi rilis

Workflow GitHub Actions membuat tiga file:
- `Converter-<versi>-win-Setup.exe`: installer Windows.
- `Converter-<versi>-win-Portable.zip`: paket portable.
- `Converter-<versi>-SHA256SUMS.txt`: checksum SHA-256 untuk memeriksa apakah file berubah atau rusak saat diunduh.

Checksum membantu mendeteksi kerusakan atau perubahan file, tetapi tanpa tanda tangan digital tidak membuktikan siapa yang menerbitkan file. Untuk penggunaan pribadi dari repository yang dikendalikan sendiri, rilis dibuat tanpa update-signing key. Updater tetap memeriksa checksum; verifikasi tanda tangan hanya aktif bila public key di `Directory.Build.props` diisi.

## Menerbitkan rilis

1. Pastikan perubahan sudah masuk ke `main` dan pemeriksaan CI berhasil.
2. Pastikan nilai `<Version>` di `Directory.Build.props` sama dengan versi pada bagian teratas `CHANGELOG.md`.
3. Pastikan branch lokal sama persis dengan `origin/main`, lalu buat dan dorong tag versi baru. Untuk rilis pertama:

```powershell
git fetch origin
git checkout main
git pull --ff-only origin main
# Tag harus dibuat dari commit yang sama dengan origin/main.
git tag -a v1.0.0 -m "Converter 1.0.0"
git push origin v1.0.0
```

Workflow Release memastikan tag menunjuk ke commit terbaru di `main`, memeriksa kecocokan versi dan changelog, lalu memastikan CI Windows x64 sukses untuk commit yang sama persis. Setelah paket dibuat, workflow juga memeriksa tiga nama aset dan isi checksum yang dibutuhkan updater dalam aplikasi. Setelah itu workflow hanya membuat installer dan ZIP portable Windows x64, lalu menerbitkan GitHub Release dengan catatan perubahan dari `CHANGELOG.md`; build dan seluruh tes tidak dijalankan ulang.

Untuk rilis berikutnya, naikkan versi di `Directory.Build.props` dan `CHANGELOG.md`, lalu gunakan tag baru, misalnya `v1.0.2` setelah rilis 1.0.1 ini. Jangan memakai ulang tag versi yang sudah diterbitkan.

## Penandatanganan Windows

Tanda tangan update (ECDSA) dan sertifikat code-signing Windows (Authenticode) adalah dua hal berbeda. Rilis pribadi ini tidak memakai update-signing key. Installer juga belum memakai sertifikat Authenticode milik Converter, sehingga Windows mungkin menampilkan peringatan SmartScreen. Jangan menggunakan sertifikat milik proyek asal atau sertifikat palsu.

Bila nanti aplikasi didistribusikan ke pengguna lain, aktifkan kembali verifikasi tanda tangan update dan pertimbangkan sertifikat code-signing resmi.
