# QoL Control Console — RimWorld mod + web panel

Dua bagian dalam repo ini:

1. **`mod/QoLControlConsole/`** — mod RimWorld lengkap (C# + XML): panel cheat/QOL
   yang dikelompokkan per kategori, toggle dengan status ON/OFF eksplisit, tooltip
   efek, dan hotkey yang bisa di-rebind.
2. **`index.html` + `styles.css` + `app.js` + `fixtures/actions.json`** — panel web
   "Konsol Kontrol RimWorld" (desain arah *mod-control-console*) yang mengikuti
   UI mod: kategori yang sama, status yang sama, log aksi bergaya terminal.

## Struktur web panel

- `index.html` — markup panel (hero, search, panel kategori, console log).
- `styles.css` — design tokens (CSS variables): bg `#1c1f24`, teks `#e8e6e0`,
  aksen amber `#e2b04a`, font mono, radius 4/8, spacing 4px.
- `app.js` — render, search, toggle (persist di localStorage), hotkey global
  (`/` fokus search, `Esc` reset, tombol hotkey menjalankan aksi).
- `fixtures/actions.json` — **FIXTURE**: data aksi contoh untuk demo web; di
  dalam game daftar ini datang dari mod C# (lihat bagian mod).

## Menjalankan web panel

Statis — buka `index.html`, atau pakai preview bawaan workspace (port 3000).

## Struktur mod

```
mod/QoLControlConsole/
├── About/About.xml                    # metadata mod (RW 1.5/1.6, butuh Harmony)
├── Defs/KeyBindingDefs.xml            # hotkey rebindable (Options > Keyboard)
├── Languages/English/Keyed/Keys.xml   # string EN
├── Languages/Indonesian/Keyed/Keys.xml# string ID
└── Source/
    ├── QoLControlConsole.csproj        # butuh RIMWORLD_PATH (dll game)
    ├── ControlConsoleMod.cs           # Mod entry + settings (Options menu)
    ├── Patches.cs                     # Harmony patches + hotkey handler
    ├── ResourceActions.cs             # aksi one-shot (spawn, heal, reveal, dst)
    └── ControlPanelDialog.cs          # dialog in-game (mirror panel web)
```

## Fitur cheat/QOL

- **Toggle** (status ON/OFF eksplisit): God Mode [G], Instant Research [R],
  Konstruksi Kilat [C], Anti Mental Break [M], Perawatan Instan [P],
  Bekukan Kebutuhan [N].
- **One-shot**: Spawn +500 Baja / +500 Emas / +200 Komponen [1],
  Panggil Kapal Dagang [4], Sembuhkan Semua [H], Singkap Peta [X],
  Usir Raider [K].

## Build mod

Butuh RimWorld terpasang (untuk `Assembly-CSharp.dll`) dan .NET Framework 4.7.2
targeting pack (Mono/msbuild di Linux juga jadi):

```sh
cd mod/QoLControlConsole/Source
dotnet build -p:RimWorldPath="/path/ke/RimWorld"
```

Hasil `QoLControlConsole.dll` otomatis masuk `mod/QoLControlConsole/Assemblies/`.
Salin folder `QoLControlConsole` ke `RimWorld/Mods/`, aktifkan Harmony + mod ini.
Belum diverifikasi: build C# (butuh path instalasi RimWorld, tidak ada di
workspace ini) dan uji in-game.

## Desain web (ringkas)

Arah *Konsol Kontrol RimWorld*: instrumen teknis, label monospace, status
eksplisit, aksen amber di atas netral gelap. Semua kontrol punya hover,
focus-visible, active, dan target sentuh ≥44px; skeleton saat memuat, error
state dengan Coba Lagi, empty state dengan hapus pencarian; `prefers-reduced-motion`
dimatikan animasinya.
