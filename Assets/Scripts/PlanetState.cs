// PlanetState.cs
// Menyimpan planet yang sedang aktif secara global.
// Dipakai lintas halaman: saat marker terdeteksi atau planet dipilih di galeri,
// data planet disimpan di sini, lalu halaman Info/Report membacanya.

public static class PlanetState
{
    public static PlanetData Current;
}
