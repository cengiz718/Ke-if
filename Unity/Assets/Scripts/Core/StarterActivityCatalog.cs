using System;
using System.Collections.Generic;

namespace EmirAli.Kesif
{
    [Serializable]
    public sealed class StarterActivityData
    {
        public string id;
        public string title;
        public string instruction;
        public string hint;
        public string[] choices;
        public int correctIndex;
        public int stars = 1;
    }

    // Twenty authored, playable starter questions. The 1,000 catalogue records remain
    // editorial drafts until each has a verified answer key and its own learning assets.
    public static class StarterActivityCatalog
    {
        private static readonly StarterActivityData[] Items =
        {
            Make("language", "İlk sesi bul", "Arı kelimesi hangi sesle başlar?", "Arı kelimesinin başındaki sesi düşün.", new[]{"A", "M", "S"}, 0),
            Make("self-care", "Temiz eller", "Ellerimizi neyle yıkarız?", "Su ve temizlik için kullandığımız ürünü hatırla.", new[]{"Sabun", "Oyuncak", "Yastık"}, 0),
            Make("animals", "Hayvan sesleri", "Hangi hayvan miyavlar?", "Evde beslenebilen küçük dostumuzu düşün.", new[]{"Kedi", "İnek", "At"}, 0),
            Make("professions", "Meslekler", "Hastaları kim muayene eder?", "Sağlığımıza yardımcı olan mesleği bul.", new[]{"Doktor", "Pilot", "Çiftçi"}, 0),
            Make("colors-shapes", "Şekilleri tanı", "Üç köşesi olan şekil hangisidir?", "Köşeleri say.", new[]{"Üçgen", "Kare", "Daire"}, 0),
            Make("math", "Sayıları öğren", "Bir elinde kaç parmak vardır?", "Parmaklarını sayabilirsin.", new[]{"5", "3", "8"}, 0),
            Make("logic", "Mantık zamanı", "Hangisi diğerlerinden farklıdır?", "Üçü meyve, biri taşıt.", new[]{"Elma", "Armut", "Otobüs"}, 2),
            Make("art", "Sanat atölyesi", "Sarı ve mavi karışınca hangi renk oluşur?", "İki rengi zihninde karıştır.", new[]{"Yeşil", "Mor", "Turuncu"}, 0),
            Make("music", "Ritim ve müzik", "Davul nasıl ses çıkarır?", "Davula vurulduğunda çıkan sesi düşün.", new[]{"Güm güm", "Miyav", "Vız vız"}, 0),
            Make("english", "English time", "What is the English word for kırmızı?", "Kırmızı rengin İngilizcesini hatırla.", new[]{"Red", "Blue", "Green"}, 0),
            Make("science-space", "Bilim ve uzay", "Gündüz ışık ve ısı veren yıldız hangisidir?", "Dünyamızın yakınındaki yıldızı düşün.", new[]{"Güneş", "Ay", "Mars"}, 0),
            Make("health", "Sağlıklı yaşam", "Susadığımızda ne içmeliyiz?", "Vücudumuzun ihtiyaç duyduğu içeceği seç.", new[]{"Su", "Gazoz", "Mürekkep"}, 0),
            Make("social-emotional", "Duyguları tanı", "Arkadaşın üzgünse ne yapabilirsin?", "Nazik ve yardımsever olmayı düşün.", new[]{"Ona destek olurum", "Onunla alay ederim", "Oyuncağını alırım"}, 0),
            Make("school-readiness", "Okula hazırlık", "Resim yapmak için hangisini kullanırız?", "Renklerle iz bırakan aracı bul.", new[]{"Boya kalemi", "Kaşık", "Tarak"}, 0),
            Make("stories-values", "Değerler", "Bir eşya bulduğumuzda ne yapmalıyız?", "Doğru ve dürüst davranışı seç.", new[]{"Sahibine ulaştırırız", "Saklarız", "Atarız"}, 0),
            Make("traffic-safety", "Trafik güvenliği", "Yolu nereden geçmeliyiz?", "Yayalar için güvenli geçiş yerini bul.", new[]{"Yaya geçidi", "Araçların arası", "Her yerden"}, 0),
            Make("environment", "Doğayı koru", "Kâğıtları hangi kutuya atmalıyız?", "Geri dönüşüm kutusunu düşün.", new[]{"Kâğıt geri dönüşüm", "Yemek atığı", "Pil kutusu"}, 0),
            Make("motor-skills", "Dikkat ve hareket", "Topu yakalamak için ne kullanırız?", "Vücudumuzdaki iki uzvu düşün.", new[]{"Ellerimizi", "Kulaklarımızı", "Dizimizi"}, 0),
            Make("family-life", "Aile ve günlük yaşam", "Yatmadan önce hangi alışkanlık faydalıdır?", "Dişlerimizi temiz tutmayı hatırla.", new[]{"Diş fırçalamak", "Şeker yemek", "Koşmak"}, 0),
            Make("reading-culture", "Kitap dünyası", "Kitap okurken sayfaları nasıl çevirmeliyiz?", "Kitapları özenle kullanırız.", new[]{"Nazikçe", "Yırtarak", "Islatarak"}, 0)
        };

        public static bool Validate(out string error)
        {
            var ids = new HashSet<string>();
            if (Items.Length != 20) { error = "Exactly 20 starter activities are required."; return false; }
            foreach (var item in Items)
            {
                if (item == null || string.IsNullOrWhiteSpace(item.id) || !ids.Add(item.id) ||
                    string.IsNullOrWhiteSpace(item.title) || string.IsNullOrWhiteSpace(item.instruction) ||
                    item.choices == null || item.choices.Length < 2 ||
                    item.correctIndex < 0 || item.correctIndex >= item.choices.Length)
                {
                    error = "Invalid starter activity: " + (item == null ? "null" : item.id);
                    return false;
                }
            }
            string[] expectedModules = {
                "language", "self-care", "animals", "professions", "colors-shapes",
                "math", "logic", "art", "music", "english", "science-space", "health",
                "social-emotional", "school-readiness", "stories-values", "traffic-safety",
                "environment", "motor-skills", "family-life", "reading-culture"
            };
            foreach (string moduleId in expectedModules)
                if (!ids.Contains("starter-" + moduleId))
                {
                    error = "Missing starter game for module: " + moduleId;
                    return false;
                }
            error = null;
            return true;
        }

        public static StarterActivityData Get(string moduleId)
        {
            foreach (var item in Items)
                if (item.id == "starter-" + moduleId) return Clone(item);
            return Clone(Items[0]);
        }

        private static StarterActivityData Make(string id, string title, string instruction,
            string hint, string[] choices, int correct)
        {
            return new StarterActivityData
            {
                id = "starter-" + id,
                title = title,
                instruction = instruction,
                hint = hint,
                choices = choices,
                correctIndex = correct,
                stars = 1
            };
        }

        private static StarterActivityData Clone(StarterActivityData source)
        {
            return new StarterActivityData
            {
                id = source.id,
                title = source.title,
                instruction = source.instruction,
                hint = source.hint,
                choices = (string[])source.choices.Clone(),
                correctIndex = source.correctIndex,
                stars = source.stars
            };
        }
    }
}