# Daftar Script Solar System AR Explorer

Semua script diletakkan di folder `Assets/Scripts` di project Unity. Butuh paket TextMeshPro (Window > TextMeshPro > Import TMP Essentials) dan Vuforia Engine.

## Ringkasan script dan tempat pasangnya

| Script | Dipasang di | Fungsi |
|--------|-------------|--------|
| PlanetData.cs | (asset, bukan komponen) | Struktur data planet. Buat 8 asset lewat Create > SolarSystem > Planet |
| PlanetState.cs | (tidak dipasang) | Penyimpan planet aktif global |
| ScreenManager.cs | GameObject "GameManager" | Pindah antar 9 halaman |
| Spinner.cs | Image spinner di Splash | Animasi loading berputar |
| PlanetRotator.cs | Model planet (mode marker) | Putar planet dengan geser jari |
| OrbitPivot.cs | Pivot tiap planet (tata surya) | Planet mengorbit Matahari |
| SelfSpin.cs | Planet (tata surya) | Rotasi planet pada porosnya |
| OrbitLine.cs | Objek kosong di pusat | Garis lingkaran orbit |
| ARPlanetController.cs | Image Target (marker) | Deteksi marker, set planet aktif |
| InfoPanelController.cs | InfoPanel | Isi info ringkas dari data planet |
| GalleryController.cs | GalleryPanel | Buat daftar kartu planet |
| ReportController.cs | ReportPanel | Isi laporan lengkap planet |
| MarkerController.cs | MarkerPanel | Daftar marker + unduh PNG |
| ScreenshotController.cs | GameObject mana saja | Ambil foto layar (tombol Foto) |

## Urutan pengecekan setelah impor

1. Pastikan tidak ada error merah di Console (perlu TextMeshPro dan Vuforia terpasang dulu).
2. Buat 8 asset PlanetData, isi datanya.
3. Pasang ScreenManager di GameManager, drag 9 panel ke slotnya.
4. Hubungkan tombol UI ke fungsi GoXxx() lewat On Click.
5. Pasang controller di tiap panel, drag elemen Text/Image ke slotnya.
6. Isi array planets di Gallery dan Marker controller dengan 8 PlanetData.
7. Pasang PlanetRotator di model planet (mode marker).
8. Untuk tata surya penuh: pasang OrbitPivot di pivot, SelfSpin di planet.

## Catatan penting

- Semua UI text memakai TextMeshPro (TMP_Text), bukan Text lama. Kalau UI kamu pakai Text biasa, ganti `TMP_Text` jadi `Text` dan `using TMPro;` jadi `using UnityEngine.UI;`.
- Untuk MarkerController dan ScreenshotController, kalau mau file tersimpan ke Galeri foto HP (bukan hanya folder internal app), tambahkan plugin gratis NativeGallery dari GitHub.
- Nama child di prefab (Icon, Name, Id, Preview, DownloadBtn) harus sama persis dengan yang ada di kode, karena dicari lewat transform.Find().
