Simple Todo App (C#)
Sebuah aplikasi manajemen tugas sederhana berbasis Command Line Interface (CLI) yang dibangun menggunakan bahasa pemrograman C#. Aplikasi ini dirancang untuk melatih logika dasar pemrograman, seperti penggunaan looping, list, dan conditional logic.

Fitur Utama
Tambah Todo: Menambahkan tugas baru ke dalam daftar.

Lihat Semua: Menampilkan seluruh daftar tugas yang telah dibuat dengan penomoran otomatis.

Hapus Todo: Menghapus tugas berdasarkan nomor urut yang dipilih.

Keluar: Menutup aplikasi dengan aman.

Prasyarat
Pastikan kamu telah menginstal .NET SDK di sistem kamu. Kamu bisa mengeceknya dengan menjalankan perintah ini di terminal:

Bash
dotnet --version
Cara Menjalankan
Pastikan kamu berada di direktori proyek.

Jalankan aplikasi dengan perintah berikut:

Bash
dotnet run
Penggunaan
Setelah aplikasi berjalan, kamu akan disuguhkan menu interaktif seperti berikut:

Plaintext
=== Simple Todo App ===

1. Tambah todo
2. Lihat semua
3. Hapus todo
4. Keluar
Pilihan:
Masukkan angka 1-4 sesuai dengan aksi yang ingin kamu lakukan.

Jika memilih 1, ketikkan tugasmu dan tekan Enter.

Jika memilih 3, masukkan nomor urut tugas yang ingin dihapus.

Catatan Teknis
Data Structure: Menggunakan List<string> untuk menyimpan daftar tugas secara dinamis selama aplikasi berjalan.

Logic: Aplikasi berjalan dalam while loop yang akan terus berulang hingga pengguna memilih opsi "Keluar".

Dibuat untuk tujuan pembelajaran pemrograman dasar C#.
