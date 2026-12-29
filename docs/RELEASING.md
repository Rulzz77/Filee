# Panduan rilis Converter

Panduan ini khusus untuk pengelola repository. Paket resmi Converter menargetkan Windows 10/11 x64.

## 1. Buat kunci verifikasi update

Kunci ini berbeda dari sertifikat code-signing Windows. Kunci ECDSA P-256 dipakai untuk menandatangani file checksum rilis; aplikasi menyimpan public key dan menolak update otomatis yang checksum-nya tidak memiliki tanda tangan valid.

Di Windows PowerShell, jalankan dari root repository:

```powershell
pwsh ./build/new-update-key.ps1 -PrivateKeyPath "$env:USERPROFILE\ConverterKeys\converter-update.pem"
```

Masukkan passphrase yang kuat dua kali. Script membuat private key terenkripsi di luar repository dan menampilkan public key Base64.

Salin hanya nilai public key ke elemen `FileeUpdatePublicKey` di `Directory.Build.props`, lalu commit perubahan tersebut. Jangan pernah commit file PEM private key.

## 2. Simpan private key di GitHub Actions Secrets

Buka repository GitHub → **Settings → Secrets and variables → Actions → New repository secret**. Tambahkan:

- `FILEE_UPDATE_PRIVATE_KEY`: seluruh isi file PEM private key (termasuk baris BEGIN/END).
- `FILEE_UPDATE_KEY_PASSPHRASE`: passphrase yang dipakai saat membuat private key.

Simpan backup private key dan passphrase secara terpisah di tempat aman. Jangan menaruhnya di source code, issue, pull request, atau file workflow.

Workflow Release memeriksa keberadaan public key dan kedua secret ini. Kalau salah satunya tidak tersedia atau key pair tidak cocok, penerbitan rilis gagal sebelum GitHub Release dibuat. Saat lolos, workflow membuat `SHA256SUMS.txt.sig` dan mengunggahnya bersama tiga aset Windows.

## 3. Code-signing Windows

Code-signing Authenticode adalah hal berbeda dari tanda tangan checksum update. Workflow saat ini menerbitkan installer tanpa sertifikat code-signing Converter; Windows dapat menampilkan peringatan SmartScreen. Jangan memakai sertifikat milik proyek asal atau sertifikat palsu. Integrasikan sertifikat resmi milik Converter setelah tersedia.

Script `build/sign-windows.ps1` membutuhkan sertifikat tepercaya yang sudah terpasang di CurrentUser certificate store dan proses signing timestamp. File installer yang belum ditandatangani harus tetap diberi catatan yang jelas.

## 4. Terbitkan rilis

Setelah public key di `Directory.Build.props` dan kedua GitHub Actions Secrets sudah disiapkan serta masuk ke `main`, buat tag yang sesuai dengan versi di `Directory.Build.props` dan bagian `CHANGELOG.md`.

Untuk versi saat ini:

```powershell
git fetch origin
git checkout main
git pull --ff-only origin main
git tag -a v1.0.0 -m "Converter 1.0.0"
git push origin v1.0.0
```

Workflow akan menjalankan restore, build, seluruh tes, pemeriksaan installer, membuat installer dan ZIP portable Windows x64, menandatangani checksum, lalu menerbitkan GitHub Release.

## 5. Rotasi kunci

Jangan mengganti public key secara sepihak pada rilis biasa. Build lama mempercayai public key yang dibawanya. Jika private key hilang atau diduga bocor, siapkan prosedur rotasi dan rilis transisi yang mempertahankan kemampuan pengguna versi lama memperbarui aplikasi secara aman.
