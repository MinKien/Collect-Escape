using System;
using System.Collections.Generic;
using UnityEngine;

// Tiny localization system: English / Vietnamese. The chosen language is saved in PlayerPrefs.
public static class Loc
{
    public enum Lang { English = 0, Vietnamese = 1 }

    const string PrefKey = "language";
    static readonly Dictionary<string, string[]> table = new Dictionary<string, string[]>();
    static Lang current;

    public static event Action Changed;
    public static Lang Current { get { return current; } }

    static Loc()
    {
        current = (Lang)PlayerPrefs.GetInt(PrefKey, 0);

        Add("title", "COLLECT & ESCAPE", "NHẶT CHÌA & THOÁT");
        Add("subtitle", "Find every key. Escape the dark.", "Tìm đủ chìa khóa. Thoát khỏi bóng tối.");
        Add("level1", "LEVEL 1 - THE ABANDONED HOUSE", "MÀN 1 - NGÔI NHÀ BỎ HOANG");
        Add("level1_desc", "5 keys  ·  2 ghosts  ·  4:00", "5 chìa khóa  ·  2 con ma  ·  4:00");
        Add("level2", "LEVEL 2 - THE DARK MAZE", "MÀN 2 - MÊ CUNG BÓNG TỐI");
        Add("level2_desc", "8 keys  ·  3 ghosts  ·  8:00  ·  HARD", "8 chìa khóa  ·  3 con ma  ·  8:00  ·  KHÓ");
        Add("settings", "SETTINGS", "CÀI ĐẶT");
        Add("quit", "QUIT", "THOÁT GAME");
        Add("back", "BACK", "QUAY LẠI");
        Add("vol_master", "Master volume", "Âm lượng tổng");
        Add("vol_music", "Music", "Nhạc nền");
        Add("vol_sfx", "Sound effects", "Hiệu ứng âm thanh");
        Add("language", "Language", "Ngôn ngữ");
        Add("controls", "WASD: move    Shift: run    Mouse: look    F: flashlight    Esc: pause    R: restart",
                          "WASD: di chuyển    Shift: chạy    Chuột: nhìn    F: đèn pin    Esc: tạm dừng    R: chơi lại");
        Add("hud_keys", "KEYS", "CHÌA");
        Add("intro", "Find all {0} keys to open the gate - and avoid the ghosts!\nWASD: move    Shift: run    F: flashlight    Esc: pause",
                       "Tìm đủ {0} chìa khóa để mở cổng - và tránh lũ ma!\nWASD: di chuyển    Shift: chạy    F: đèn pin    Esc: tạm dừng");
        Add("key_found", "Key found ({0}/{1})", "Đã nhặt chìa ({0}/{1})");
        Add("all_keys", "All keys found! The gate is open - RUN!", "Đã đủ chìa! Cổng đã mở - CHẠY ĐI!");
        Add("go_title", "GAME OVER", "THUA RỒI");
        Add("go_caught", "A ghost caught you!\nKeys: {0}/{1}", "Một con ma đã bắt được bạn!\nChìa khóa: {0}/{1}");
        Add("time_title", "TIME'S UP", "HẾT GIỜ");
        Add("time_info", "The darkness swallowed you...\nKeys: {0}/{1}", "Bóng tối đã nuốt chửng bạn...\nChìa khóa: {0}/{1}");
        Add("win_title", "YOU ESCAPED!", "BẠN ĐÃ THOÁT!");
        Add("win_info", "Time left: {0}", "Thời gian còn lại: {0}");
        Add("end_hint", "Press R to restart", "Nhấn R để chơi lại");
        Add("restart", "RESTART", "CHƠI LẠI");
        Add("next", "NEXT LEVEL", "MÀN TIẾP THEO");
        Add("menu", "MAIN MENU", "MENU CHÍNH");
        Add("paused", "PAUSED", "TẠM DỪNG");
        Add("resume", "RESUME", "TIẾP TỤC");
        Add("beat_game", "You beat the game!", "Bạn đã phá đảo trò chơi!");
    }

    static void Add(string key, string en, string vi)
    {
        table[key] = new[] { en, vi };
    }

    public static string T(string key)
    {
        string[] row;
        if (!table.TryGetValue(key, out row)) return key;
        return row[(int)current];
    }

    public static string F(string key, params object[] args)
    {
        return string.Format(T(key), args);
    }

    public static void Set(Lang lang)
    {
        if (lang == current) return;
        current = lang;
        PlayerPrefs.SetInt(PrefKey, (int)lang);
        PlayerPrefs.Save();
        if (Changed != null) Changed();
    }
}
