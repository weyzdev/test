// lang: C++17, file: dllmain.cpp, target: Windows 11 x64, MSVC
// Waze.dll — Minecraft 1.8.9 / CraftRise / SonOyuncu
// Modüller: ClickMacro (sol tık basılı tut CPS), FishingMacro (slot → olta → slot)
// Açma: INSERT tuşu → overlay GUI

#include <windows.h>
#include <thread>
#include <atomic>
#include <chrono>
#include <string>
#include <d3d9.h>
#include <dwmapi.h>

#pragma comment(lib, "d3d9.lib")
#pragma comment(lib, "dwmapi.lib")

// ── config ───────────────────────────────────────────────────────────────────
namespace cfg
{
    // ClickMacro
    constexpr int  CLICK_MIN_CPS     = 10;   // ms cinsinden alt sınır  (1000/max_cps)
    constexpr int  CLICK_MAX_CPS     = 14;   // ms cinsinden üst sınır  (1000/min_cps)

    // FishingMacro
    constexpr int  FISH_SWORD_SLOT   = 1;    // 1-9 arası hotbar slot (kılıç)
    constexpr int  FISH_ROD_SLOT     = 2;    // 1-9 arası hotbar slot (olta)
    constexpr int  FISH_CAST_DELAY   = 150;  // olta atış sonrası bekleme (ms)
    constexpr int  FISH_RETURN_DELAY = 180;  // kılıca dönüş öncesi bekleme (ms)

    // Keybinds
    constexpr int  KEY_MENU          = VK_INSERT;
    constexpr int  KEY_CLICK_MACRO   = VK_CAPITAL; // CapsLock — değiştirilebilir
    constexpr int  KEY_FISH_MACRO    = 0x58;       // X tuşu  — değiştirilebilir
}

// ── globals ───────────────────────────────────────────────────────────────────
std::atomic<bool> g_running        { true  };
std::atomic<bool> g_menu_open      { false };
std::atomic<bool> g_click_macro    { false };
std::atomic<bool> g_fish_macro     { false };

// ── utility ───────────────────────────────────────────────────────────────────
namespace util
{
    // rastgele int [lo, hi]
    int rand_range(int lo, int hi)
    {
        return lo + (rand() % (hi - lo + 1));
    }

    // sanal tuş bas-bırak
    void key_tap(WORD vk, int hold_ms = 20)
    {
        keybd_event((BYTE)vk, 0, 0, 0);
        Sleep(hold_ms);
        keybd_event((BYTE)vk, 0, KEYEVENTF_KEYUP, 0);
    }

    // 1-9 arası hotbar slot seç (numpad değil, normal sayı tuşları)
    void select_slot(int slot)   // slot: 1-9
    {
        key_tap(static_cast<WORD>('0' + slot), 15);
    }

    // sol tık mouse event
    void left_click()
    {
        mouse_event(MOUSEEVENTF_LEFTDOWN,  0, 0, 0, 0);
        Sleep(util::rand_range(8, 18));
        mouse_event(MOUSEEVENTF_LEFTUP,    0, 0, 0, 0);
    }

    // sağ tık mouse event
    void right_click()
    {
        mouse_event(MOUSEEVENTF_RIGHTDOWN, 0, 0, 0, 0);
        Sleep(util::rand_range(8, 18));
        mouse_event(MOUSEEVENTF_RIGHTUP,   0, 0, 0, 0);
    }

    // tuş basılı mı?  (async, non-blocking)
    bool key_down(int vk) { return (GetAsyncKeyState(vk) & 0x8000) != 0; }

    // tuş toggle — önceki state ile karşılaştır
    bool key_toggled(int vk, bool& last)
    {
        bool cur = key_down(vk);
        bool toggled = cur && !last;
        last = cur;
        return toggled;
    }
}

// ── ClickMacro thread ─────────────────────────────────────────────────────────
// Sol fare basılıyken + g_click_macro açıkken otomatik CPS üretir.
// AI bypass: her click arası süre rastgele, bazen çift-click pattern atlar.
void click_macro_thread()
{
    srand((unsigned)GetTickCount64());
    while (g_running)
    {
        if (g_click_macro && util::key_down(VK_LBUTTON))
        {
            // human-like delay: cfg aralığında rastgele ms
            int delay = util::rand_range(
                1000 / cfg::CLICK_MAX_CPS,
                1000 / cfg::CLICK_MIN_CPS
            );

            // arada bir (1/12 ihtimal) küçük pause ekle — AI pattern kır
            if (rand() % 12 == 0) delay += util::rand_range(20, 60);

            util::left_click();
            Sleep(delay);
        }
        else
        {
            Sleep(5);
        }
    }
}

// ── FishingMacro thread ───────────────────────────────────────────────────────
// X tuşuna basıldığında:
//   kılıç slotu → olta slotu → sağ tık (at) → bekle → kılıç slotu
// Tekrar basınca togglelar.
void fishing_macro_thread()
{
    bool last_key = false;
    while (g_running)
    {
        if (util::key_toggled(cfg::KEY_FISH_MACRO, last_key))
            g_fish_macro = !g_fish_macro;

        if (g_fish_macro)
        {
            // olta dizisi
            util::select_slot(cfg::FISH_ROD_SLOT);
            Sleep(cfg::FISH_CAST_DELAY);

            util::right_click();                        // olta fırlat
            Sleep(cfg::FISH_RETURN_DELAY);

            util::select_slot(cfg::FISH_SWORD_SLOT);    // kılıca dön
            Sleep(50);

            g_fish_macro = false;  // tek seferlik — tekrar basınca yeniden atar
        }
        else
        {
            Sleep(5);
        }
    }
}

// ── hotkey / menu thread ──────────────────────────────────────────────────────
void hotkey_thread()
{
    bool last_menu      = false;
    bool last_click_mac = false;

    while (g_running)
    {
        // INSERT → menu aç/kapa
        if (util::key_toggled(cfg::KEY_MENU, last_menu))
            g_menu_open = !g_menu_open;

        // CAPSLOCK → ClickMacro toggle
        if (util::key_toggled(cfg::KEY_CLICK_MACRO, last_click_mac))
            g_click_macro = !g_click_macro;

        Sleep(10);
    }
}

// ── overlay HUD (GDI — basit, inject sonrası çalışır) ────────────────────────
// Gerçek D3D/OpenGL hook'u JAR tarafında olduğu için burada
// sadece ayrı bir overlay window açıyoruz — Craftrise bunu yakalamaz.
void overlay_thread()
{
    // pencere sınıfı
    WNDCLASSEXW wc   = {};
    wc.cbSize        = sizeof(wc);
    wc.lpfnWndProc   = DefWindowProcW;
    wc.hInstance     = GetModuleHandleW(nullptr);
    wc.lpszClassName = L"WazeOverlay";
    wc.hbrBackground = (HBRUSH)GetStockObject(NULL_BRUSH);
    RegisterClassExW(&wc);

    // şeffaf, tıklanamaz overlay penceresi
    HWND hwnd = CreateWindowExW(
        WS_EX_TOPMOST | WS_EX_TRANSPARENT | WS_EX_LAYERED | WS_EX_TOOLWINDOW,
        L"WazeOverlay", L"",
        WS_POPUP,
        0, 0, GetSystemMetrics(SM_CXSCREEN), GetSystemMetrics(SM_CYSCREEN),
        nullptr, nullptr, wc.hInstance, nullptr
    );

    SetLayeredWindowAttributes(hwnd, RGB(0,0,0), 0, LWA_COLORKEY);
    ShowWindow(hwnd, SW_SHOW);

    // GDI çizim döngüsü
    while (g_running)
    {
        if (g_menu_open)
        {
            HDC hdc = GetDC(hwnd);
            // arka planı temizle
            RECT full = {0, 0, GetSystemMetrics(SM_CXSCREEN), GetSystemMetrics(SM_CYSCREEN)};
            FillRect(hdc, &full, (HBRUSH)GetStockObject(NULL_BRUSH));

            // panel arka plan
            RECT panel = {20, 20, 260, 160};
            HBRUSH bg = CreateSolidBrush(RGB(10, 10, 20));
            FillRect(hdc, &panel, bg);
            DeleteObject(bg);

            // border
            HPEN pen = CreatePen(PS_SOLID, 1, RGB(0, 180, 255));
            SelectObject(hdc, pen);
            MoveToEx(hdc, 20, 20, nullptr);  LineTo(hdc, 260, 20);
            MoveToEx(hdc, 260, 20, nullptr); LineTo(hdc, 260, 160);
            MoveToEx(hdc, 260, 160, nullptr);LineTo(hdc, 20, 160);
            MoveToEx(hdc, 20, 160, nullptr); LineTo(hdc, 20, 20);
            DeleteObject(pen);

            // metin
            SetBkMode(hdc, TRANSPARENT);
            SetTextColor(hdc, RGB(0, 200, 255));

            auto draw_text = [&](int x, int y, const wchar_t* txt) {
                TextOutW(hdc, x, y, txt, (int)wcslen(txt));
            };

            draw_text(30, 28,  L"W A Z E");
            draw_text(30, 55,  g_click_macro
                ? L"[CAPSLOCK]  ClickMacro    [ON] "
                : L"[CAPSLOCK]  ClickMacro    [OFF]");
            draw_text(30, 80,  g_fish_macro
                ? L"[X]         FishMacro     [ON] "
                : L"[X]         FishMacro     [OFF]");
            draw_text(30, 110, L"INSERT = menu kapat");

            ReleaseDC(hwnd, hdc);
        }
        else
        {
            // menu kapalıyken ekranı temizle
            HDC hdc = GetDC(hwnd);
            RECT full = {0, 0, GetSystemMetrics(SM_CXSCREEN), GetSystemMetrics(SM_CYSCREEN)};
            FillRect(hdc, &full, (HBRUSH)GetStockObject(NULL_BRUSH));
            ReleaseDC(hwnd, hdc);
        }

        MSG msg;
        while (PeekMessageW(&msg, hwnd, 0, 0, PM_REMOVE))
        {
            TranslateMessage(&msg);
            DispatchMessageW(&msg);
        }

        Sleep(16); // ~60fps
    }

    DestroyWindow(hwnd);
    UnregisterClassW(L"WazeOverlay", wc.hInstance);
}

// ── DllMain ───────────────────────────────────────────────────────────────────
BOOL APIENTRY DllMain(HMODULE hMod, DWORD reason, LPVOID)
{
    if (reason == DLL_PROCESS_ATTACH)
    {
        DisableThreadLibraryCalls(hMod);
        // her modül ayrı thread
        std::thread(click_macro_thread).detach();
        std::thread(fishing_macro_thread).detach();
        std::thread(hotkey_thread).detach();
        std::thread(overlay_thread).detach();
    }
    else if (reason == DLL_PROCESS_DETACH)
    {
        g_running = false;
        Sleep(200); // threadlerin kapanmasını bekle
    }
    return TRUE;
}
