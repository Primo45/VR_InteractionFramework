using System.Collections.Generic;

/// <summary>
/// Thai name + "good choice / should avoid" for every item on the 3อ. 3ส. tables (key = GameObject name).
/// Edit here to change the answer key.
/// </summary>
public static class HealthChoiceCatalog
{
    public struct Entry
    {
        public string Thai; public bool Good; public string Group;
        public Entry(string th, bool good, string group) { Thai = th; Good = good; Group = group; }
    }

    static readonly Dictionary<string, Entry> map = new Dictionary<string, Entry>();
    static void A(string group, string key, string th, bool good) => map[key] = new Entry(th, good, group);

    static HealthChoiceCatalog()
    {
        const string F = "อาหาร", E = "ออกกำลังกาย", M = "อารมณ์", S = "บุหรี่", L = "สุรา";
        // อาหาร – แป้ง
        A(F, "brown_rice", "ข้าวกล้อง", true); A(F, "wholewheat_bread", "ขนมปังโฮลวีต", true);
        A(F, "instant_noodles", "บะหมี่กึ่งสำเร็จรูป", false); A(F, "sticky_rice", "ข้าวเหนียว", false); A(F, "white_bread_butter", "ขนมปังขาวทาเนย", false);
        // โปรตีน
        A(F, "boiled_chicken", "อกไก่ต้ม", true); A(F, "boiled_egg", "ไข่ต้ม", true); A(F, "steamed_fish", "ปลานึ่ง", true); A(F, "tofu", "เต้าหู้", true);
        A(F, "fried_chicken", "ไก่ทอด", false); A(F, "moo_kratha", "หมูกระทะ", false); A(F, "pork_belly", "หมูสามชั้น", false); A(F, "sausage", "ไส้กรอก", false);
        // ผัก ผลไม้
        A(F, "apple", "แอปเปิล", true); A(F, "broccoli", "บรอกโคลี", true); A(F, "guava", "ฝรั่ง", true); A(F, "morning_glory", "ผักบุ้ง", true); A(F, "papaya", "มะละกอ", true);
        A(F, "candied_fruit", "ผลไม้เชื่อม", false); A(F, "durian", "ทุเรียน", false); A(F, "longan", "ลำไย", false); A(F, "mango", "มะม่วงสุก", false);
        // ไขมัน
        A(F, "nuts", "ถั่ว", true); A(F, "small_oil", "น้ำมันพืช (ใช้น้อย)", true);
        A(F, "butter", "เนย", false); A(F, "coconut_milk", "กะทิ", false); A(F, "fries", "เฟรนช์ฟรายส์", false); A(F, "lard", "น้ำมันหมู", false); A(F, "margarine", "มาการีน", false);
        // เค็ม / ปรุงรส
        A(F, "chili", "พริก", true); A(F, "herbs", "สมุนไพร", true); A(F, "lime", "มะนาว", true);
        A(F, "fish_sauce", "น้ำปลา", false); A(F, "msg", "ผงชูรส", false); A(F, "pickles", "ผักดอง", false); A(F, "salt", "เกลือ", false); A(F, "salted_fish", "ปลาเค็ม", false); A(F, "seasoning", "ผงปรุงรส", false);
        // ขนม
        A(F, "fruit_cup", "ผลไม้สด", true); A(F, "yogurt", "โยเกิร์ต", true);
        A(F, "cake", "เค้ก", false); A(F, "chips", "มันฝรั่งทอด", false); A(F, "donut", "โดนัท", false); A(F, "ice_cream", "ไอศกรีม", false); A(F, "thong_yip", "ทองหยิบ", false);
        // เครื่องดื่ม
        A(F, "green_tea", "ชาเขียวไม่หวาน", true); A(F, "skim_milk", "นมพร่องมันเนย", true); A(F, "water", "น้ำเปล่า", true);
        A(F, "bubble_tea", "ชานมไข่มุก", false); A(F, "coffee_3in1", "กาแฟ 3in1", false); A(F, "soda", "น้ำอัดลม", false); A(F, "sweet_drink", "น้ำหวาน", false);
        // ควบคุมอาหาร
        A(F, "food_diary", "สมุดบันทึกอาหาร", true); A(F, "health_plate", "จานสุขภาพ 2:1:1", true); A(F, "nutrition_label", "ฉลากโภชนาการ", true);
        A(F, "scale", "เครื่องชั่งน้ำหนัก", true); A(F, "small_plate", "จานใบเล็ก", true); A(F, "tape_measure", "สายวัดรอบเอว", true);
        A(F, "buffet_plate", "จานบุฟเฟต์", false);
        // สุรา
        A(L, "hotline_1413", "สายด่วนเลิกเหล้า 1413", true); A(L, "no_alcohol_sign", "ป้ายงดดื่มสุรา", true);
        A(L, "beer_bottle", "เบียร์ขวด", false); A(L, "beer_can", "เบียร์กระป๋อง", false); A(L, "fried_snack", "กับแกล้มทอด", false);
        A(L, "herbal_drink", "ยาดอง", false); A(L, "liquor_glass", "แก้วเหล้า", false); A(L, "white_liquor", "เหล้าขาว", false); A(L, "wine", "ไวน์", false);
        // บุหรี่
        A(S, "gum", "หมากฝรั่งนิโคติน", true); A(S, "hotline_1600", "สายด่วนเลิกบุหรี่ 1600", true); A(S, "nicotine_patch", "แผ่นแปะนิโคติน", true); A(S, "no_smoking_sign", "ป้ายห้ามสูบบุหรี่", true);
        A(S, "ashtray", "ที่เขี่ยบุหรี่", false); A(S, "cig_pack", "ซองบุหรี่", false); A(S, "cigarette", "บุหรี่", false); A(S, "lighter", "ไฟแช็ก", false); A(S, "vape", "บุหรี่ไฟฟ้า", false);
        // อารมณ์ / ความเครียด
        A(M, "alarm_clock", "นาฬิกาปลุก (นอนตรงเวลา)", true); A(M, "book", "หนังสือ", true); A(M, "family_photo", "รูปครอบครัว", true); A(M, "headphones", "หูฟังฟังเพลง", true);
        A(M, "meditation_cushion", "เบาะนั่งสมาธิ", true); A(M, "phone_call", "โทรคุยกับคนสนิท", true); A(M, "pillow", "หมอน (นอนพักผ่อน)", true); A(M, "potted_plant", "ต้นไม้", true);
        A(M, "coffee_cups", "กาแฟหลายแก้ว", false); A(M, "energy_drink", "เครื่องดื่มชูกำลัง", false); A(M, "paper_pile", "กองงาน", false);
        // ออกกำลังกาย
        A(E, "ball", "ลูกบอล", true); A(E, "dumbbell", "ดัมเบล", true); A(E, "jump_rope", "เชือกกระโดด", true); A(E, "resistance_band", "ยางยืดออกกำลังกาย", true);
        A(E, "running_shoes", "รองเท้าวิ่ง", true); A(E, "smartwatch", "นาฬิกาวัดก้าว", true); A(E, "sport_bottle", "ขวดน้ำออกกำลังกาย", true); A(E, "stopwatch", "นาฬิกาจับเวลา", true); A(E, "yoga_mat", "เสื่อโยคะ", true);
        A(E, "car_key", "กุญแจรถ (ขับรถแทนเดิน)", false); A(E, "game_controller", "จอยเกม", false); A(E, "phone_game", "เล่นเกมมือถือ", false);
        A(E, "sofa_snack", "นั่งโซฟากินขนม", false); A(E, "sports_drink", "เครื่องดื่มเกลือแร่", false); A(E, "tv_remote", "รีโมตทีวี", false);
        // Post-it บนกระดาน
        const string P = "พฤติกรรม";
        A(P, "postit_bike", "ปั่นจักรยาน", true); A(P, "postit_breathing", "ฝึกหายใจคลายเครียด", true); A(P, "postit_guitar", "เล่นดนตรีผ่อนคลาย", true);
        A(P, "postit_hotline", "โทรสายด่วนขอคำปรึกษา", true); A(P, "postit_sleep", "นอนหลับให้เพียงพอ", true); A(P, "postit_stairs", "เดินขึ้นบันได", true);
        A(P, "postit_dark_room", "นอนในห้องมืดสนิท", true);
        A(P, "postit_buffet", "กินบุฟเฟต์บ่อย", false); A(P, "postit_elevator", "ใช้ลิฟต์ตลอด", false); A(P, "postit_late_eating", "กินดึก", false);
        A(P, "postit_no_warmup", "ออกกำลังกายไม่วอร์มอัป", false); A(P, "postit_phone_late", "เล่นมือถือก่อนนอน", false);
        A(P, "postit_sofa_tv", "นั่งดูทีวีทั้งวัน", false); A(P, "postit_stress_drink", "ดื่มแก้เครียด", false);
    }

    public static bool TryGet(string key, out Entry e) => map.TryGetValue(key, out e);
    public static bool Contains(string key) => map.ContainsKey(key);
    public static IEnumerable<string> Keys => map.Keys;
    public static int GoodTotal { get { int n = 0; foreach (var e in map.Values) if (e.Good) n++; return n; } }
}
