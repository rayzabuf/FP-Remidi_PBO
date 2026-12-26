
# Flappy Bird - Remedial PBO

## Deskripsi
Flappy Bird merupakan game sederhana yang dibuat menggunakan bahasa pemrograman C# dengan Windows Forms. Game ini dibuat untuk memenuhi tugas remedial mata kuliah Pemrograman Berorientasi Objek.

Pemain mengendalikan burung agar dapat melewati celah di antara pipa tanpa menabraknya.

## Fitur Game
- Bird Movement: Burung bergerak menggunakan sistem gravitasi dan dapat melompat dengan tombol Space.
- Random Pipe: Posisi celah pipa dibuat secara acak.
- Score System: Pemain mendapatkan poin setiap berhasil melewati pipa.
- High Score: Game menyimpan skor tertinggi pemain.
- Level System: Level meningkat setiap mendapatkan 5 poin, sehingga permainan menjadi lebih sulit.
- Collision Detection: Game berakhir ketika burung menabrak pipa atau keluar dari batas layar.
- Restart: Pemain dapat memulai permainan kembali setelah Game Over.

## Konsep OOP yang Digunakan

1. Encapsulation
   Menggunakan access modifier seperti private dan protected untuk membatasi akses terhadap data.

2. Inheritance
   Class Bird dan Pipe mewarisi class GameObjects.

3. Polymorphism
   Method Update() dan Draw() diimplementasikan sesuai kebutuhan masing-masing objek.

4. Abstraction
   Class GameObjects menggunakan abstract class dan abstract method sebagai kerangka dasar objek game.

## Teknologi
- Bahasa Pemrograman: C#
- Framework: .NET 8
- Platform: Windows Forms
- IDE: Visual Studio Code

## Struktur Project

```text
FP-Remidi_PBO/
├── FlappyBird/
│   └── Models/
│       ├── Bird.cs
│       ├── GameObjects.cs
│       ├── Pipe.cs
│       └── PipePair.cs
├── GameForm.cs
├── Program.cs
└── FlappyBird.csproj
```

## Cara Menjalankan
1. Pastikan Windows dan .NET 8 SDK sudah terpasang.
2. Clone repository ini.
3. Buka folder project melalui Visual Studio Code.
4. Buka terminal pada folder yang berisi file .csproj.
5. Jalankan perintah:

```bash
dotnet restore
dotnet build
dotnet run
```

## Kontrol Permainan
- SPACE: Memulai permainan dan membuat burung melompat.
- R: Memulai ulang permainan setelah Game Over.

## Author
Nama: Muhammad Rayza Buftiem
Mata Kuliah: Pemrograman Berorientasi Objek
Tugas: Remedial PBO - Flappy Bird
