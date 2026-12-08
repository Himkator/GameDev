using System.Collections.Generic;

public static class LocTable
{
    public static readonly string[] Languages = { "kk", "ru", "en" };

    static readonly Dictionary<string, string[]> texts = new()
    {
        // HUD
        { "lbl_coins",        new[] { "Тиындар",              "Монеты",                  "Coins" } },
        { "lbl_time",         new[] { "Уақыт",                "Время",                   "Time" } },
        { "lbl_level",        new[] { "Деңгей",               "Уровень",                 "Level" } },

        // panels and buttons
        { "msg_level_done",   new[] { "Деңгей аяқталды!",     "Уровень пройден!",        "Level complete!" } },
        { "msg_game_done",    new[] { "СЕН ЖЕҢДІҢ!",          "ВЫ ПОБЕДИЛИ!",            "YOU WIN!" } },
        { "msg_you_died",     new[] { "Сен жеңілдің",         "Вы погибли",              "You died" } },
        { "btn_extra_life",   new[] { "+1 өмір (жарнама)",    "+1 жизнь (реклама)",      "+1 life (ad)" } },
        { "btn_restart",      new[] { "Қайта бастау",         "Заново",                  "Restart" } },
        { "btn_menu",         new[] { "Мәзір",                "Меню",                    "Menu" } },
        { "btn_next",         new[] { "Келесі деңгей",        "Следующий уровень",       "Next level" } },
        { "btn_play",         new[] { "Ойнау",                "Играть",                  "Play" } },
        { "btn_back",         new[] { "Артқа",                "Назад",                   "Back" } },
        { "btn_quit",         new[] { "Шығу",                 "Выход",                   "Quit" } },
        { "btn_settings",     new[] { "Баптаулар",            "Настройки",               "Settings" } },

        // settings
        { "lbl_music",        new[] { "Музыка",               "Музыка",                  "Music" } },
        { "lbl_sfx",          new[] { "Дыбыстар",             "Звуки",                   "SFX" } },
        { "lbl_language",     new[] { "Тіл",                  "Язык",                    "Language" } },
        { "btn_privacy",      new[] { "Құпиялылық саясаты",   "Политика конфиденциальности", "Privacy policy" } },
        { "btn_privacy_opts", new[] { "Құпиялылық опциялары", "Параметры конфиденциальности", "Privacy options" } },

        // level hints (shown when a level starts)
        { "lvl1_desc",        new[] { "Жеңу үшін барлық тиындарды жина", "Собери все монеты, чтобы победить", "Collect all coins to win" } },
        { "lvl2_desc",        new[] { "Ату үшін FIRE батырмасын бас",    "Нажми FIRE, чтобы стрелять",        "Tap FIRE to shoot" } },
        { "lvl3_desc",        new[] { "Қара, зеңбірек!",                 "Смотри, пушка!",                    "Look, a cannon!" } },
        { "lvl4_desc",        new[] { "Абайла, бұқа!",                   "Берегись, бык!",                    "Watch out, a bull!" } },
        { "lvl5_desc",        new[] { "Ол бізді қуып келе жатыр ма???",  "Он за нами гонится???",             "Is he chasing us???" } },
        { "lvl6_desc",        new[] { "Олардың бәрінен сақ бол",         "Остерегайся их всех",               "Be careful with all of them" } },
        { "lvl7_desc",        new[] { "Босспен шайқас",                  "Сразись с боссом",                  "Fight the Boss" } },
    };

    public static bool Has(string key) => texts.ContainsKey(key);

    public static string Get(string key, string language)
    {
        if (!texts.TryGetValue(key, out string[] row)) return key;
        int index = System.Array.IndexOf(Languages, language);
        if (index < 0) index = 2;
        return string.IsNullOrEmpty(row[index]) ? row[2] : row[index];
    }
}