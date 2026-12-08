# Waze

Minecraft 1.8.9 / CraftRise / SonOyuncu için inject tabanlı hile.

## Yapı

```
WazeLoader/   — C# loader (injection)
WazeDll/      — C++ DLL (ClickMacro, FishingMacro, HUD overlay)
Bin/          — derlenmiş waze.dll buraya gelir
data          — loader versiyon + hash dosyası
```

## Derleme

**DLL (MSVC x64):**
```
mkdir build && cd build
cmake .. -G "Visual Studio 17 2022" -A x64
cmake --build . --config Release
```
Çıktı: `build/Release/waze.dll` → `Bin/waze.dll` olarak kopyala.

**Loader (dotnet):**
```
cd WazeLoader
dotnet publish -c Release -r win-x64
```

## Kullanım

1. `WazeLoader.exe` yönetici olarak çalıştır.
2. Oyunu aç (craftrise-x64 / javaw).
3. `INSERT` → overlay menü.
4. `CAPSLOCK` → ClickMacro aç/kapa.
5. `X` → FishingMacro (slot değiştir → olta at → geri dön).

## Keybind değiştirme

`dllmain.cpp` içinde `cfg::` namespace — derleme öncesi değiştir.
