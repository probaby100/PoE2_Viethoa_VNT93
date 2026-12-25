# HƯỚNG DẪN DỊCH THUẬT & CHUẨN HÓA KỸ THUẬT
## Dự án Việt hóa *Pillars of Eternity II: Deadfire* (`v5.1.0.266319` — Base Game + 3 DLC Lớn + Chế độ Theo lượt)

> **Phiên bản game chuẩn:** `5.1.0.266319` (Unity `2019.4.41f1 x64 MonoBleedingEdge` — Base Game + *Beast of Winter* + *Seeker, Slayer, Survivor* + *The Forgotten Sanctum* + 9 gói phụ `laxa..laxi` + Chế độ Đánh theo lượt *Turn-Based Mode*)
> **Thư mục game gốc (100% Chỉ đọc — Read-Only):** `d:\Pillars of Eternity II` *(69.920 tệp — TUYỆT ĐỐI không ghi, sửa, xóa bất kỳ tệp nào; kiểm chứng bằng `verify_readonly.py --check`)*
> **Tổng khối lượng dịch (`92.169` mục):** `91.708` mục `.stringtable` không rỗng (`1.695` tệp từ `13` gói `*exported`: `63.844` hội thoại, `20.127` bảng hệ thống `game/`, `4.982` thoại nền `chatter/`, `2.755` nhiệm vụ `quests/`) + `461` dòng tiêu đề vai trò `<localized_text>` trong `credits` (`gui.unity3d`).
> **Thư viện thuật ngữ chuẩn (Kế thừa 100% Canon PoE 1):** `Tai_Lieu_Tra_Cuu\THU_VIEN_THUAT_NGU.json` (bảo toàn **1.213/1.213 thuật ngữ canon PoE 1** + mở rộng trọn vẹn Deadfire; **435/435 mục AutoLink Glossary** duy nhất 100% trên cả `Bản 50` và `Bản 100`) & `Tai_Lieu_Tra_Cuu\TRA_CUU_THUAT_NGU_PILLARS_OF_ETERNITY_2.xlsx` (8 trang liên kết).
> **Hai chế độ bản dịch song song:**
> - **`Bản 50`** *(Giữ thuật ngữ tra cứu Wiki/Build EN)*: Dịch 100% cốt truyện, hội thoại, sách, nhật ký, mô tả chiêu/vật phẩm sang tiếng Việt hiện đại sắc gọn; **giữ nguyên tiếng Anh** cho tên Lớp, Phân lớp, 55 Đa lớp (*Multiclass*), Chủng tộc, Văn hóa, Thuộc tính, 16 Kỹ năng, 10 Tính cách, Chiêu thức/Phép/Hệ phép, 18 Trạng thái bất lợi & 18 Trạng thái tăng cường (*Affliction/Inspiration*), Trang bị/Phù phép, cơ chế Deadfire (*Empower, Power Level, Penetration, Armor Rating, Hải chiến/Tàu thuyền, Chế độ Theo lượt*), Địa danh, Phe phái và danh từ Lore cốt lõi Eora. **Dịch tự nhiên tiếng Việt mọi từ phổ thông trong lời thoại.**
> - **`Bản 100`** *(Thuần Việt toàn diện)*: Việt hóa trọn vẹn mọi thuật ngữ, hệ thống, địa danh, phe phái và danh từ thế giới quan có nghĩa sang **tiếng Việt hiện đại sáng rõ, không rậm Hán-Việt, không chèn ngoặc đơn giải thích tiếng Anh `(Term)`**; chỉ giữ nguyên tên riêng nhân vật/thần linh và từ mượn văn hóa/conlang đặc thù của Eora.

---

## 1. TRIẾT LÝ NGÔN NGỮ: "TIẾNG VIỆT HIỆN ĐẠI SẮC GỌN — ĐỌC MỘT LẦN LÀ HIỂU"

### 1.1 Năm nguyên tắc vàng bắt buộc
1. **Tiếng Việt hiện đại là ưu tiên số 1 (KHÔNG RẬM HÁN-VIỆT):**
   - Bất cứ khi nào tiếng Việt hiện đại diễn đạt đủ nghĩa, tự nhiên và giàu hình ảnh, **BẮT BUỘC dùng tiếng Việt hiện đại** thay vì chữ Hán-Việt nặng nề kiểu tiên hiệp/kiếm hiệp.
   - Thước đo biên tập: **một người Việt 20 tuổi đọc một lần hiểu ngay**, không phải khựng lại đoán nghĩa từ cổ.
   - Chỉ dùng các từ Hán-Việt quen thuộc trong đời sống và kỳ ảo phương Tây (*Hiệp sĩ, Pháp sư, Giáo sĩ, Đế chế, Cộng hòa, Lãnh chúa, Nữ hoàng, Hoàng tử, Đô đốc, Thuyền trưởng, Pháo đài, Nghi lễ, Hồn thuật, Siêu hình học*) khi chúng gọn và tự nhiên hơn mọi lựa chọn khác.
2. **Nhịp thoại tự nhiên — Chống "dịch máy" (Anti-Translationese):**
   - Độ dài hội thoại tiếng Việt mục tiêu khoảng **1,05–1,13× độ dài ký tự tiếng Anh** — gọn, chắc, có nhịp nói.
   - Loại bỏ hoàn toàn các cấu trúc dịch máy kiểu AI: không lạm dụng *"một cách..."*, *"Thế còn việc... thì sao?"*, *"Không thể... sao?"*, *"một trăm phần trăm là..."*, *"việc mà anh ấy đã làm"*, *"điều này khiến tôi..."*.
   - Biết ngắt câu dài tiếng Anh bằng dấu phẩy, gạch ngang (`—`) hoặc tách câu dứt khoát theo nhịp diễn xuất của nhân vật.
3. **Phân tầng giọng nói & Không tự kiểm duyệt (Tiered Register & Zero Self-Censorship):**
   - *Deadfire* là thế giới hải tặc, thuộc địa, chính trị thuộc địa thực dụng, tín ngưỡng thần linh khốc liệt và hài đen sắc lẻm. "Dễ hiểu" **KHÔNG** có nghĩa là pha tiếng lóng mạng Gen Z (*"ảo ma"*, *"out trình"*, *"vãi chưởng"*).
   - **TUYỆT ĐỐI KHÔNG làm mềm hay tự kiểm duyệt** lời chửi thề, tiếng lóng hải tặc, lời đùa mặn hay ngôn ngữ thô bạo của bản gốc tiếng Anh:
     - Giọng hải tặc phong trần, văng tục tự nhiên của **Serafen**, **Mirke**, **Thuyền trưởng Aeldys**, **Benweth** và thủy thủ đoàn Príncipi (*"bastard"*, *"shite"*, *"fuck"*, *"arse"*, *"bloody"* → dịch đúng lực: *"thằng khốn"*, *"đồ rác rưởi"*, *"mẹ kiếp"*, *"đếch quan tâm"*, *"chết bầm"* — tuyệt đối không dùng từ cấm `chết tiệt`!).
     - Giọng chợ búa ngang tàng của **Iselmyr** đối lập hoàn toàn với giọng học giả lịch thiệp của **Aloth**.
     - Giọng đi biển mộc mạc hài hước khô khan của **Edér**; giọng nhiệt thành chất phác miền quê Readceras của **Xoti**; giọng phóng khoáng hoa mỹ của **Tekēhu**; giọng sĩ quan hải quân gọn sắc của **Maia Rua**; giọng quý tộc Vailia kiêu hãnh của **Pallegina**; giọng lạnh lùng trí thức của **Ydwin**; giọng tỉnh bơ bi quan của **Fassina**; giọng hèn nhát kịch tính của **Vatnir**.
     - Khẩu khí quân vương uy nghiêm của **Nữ hoàng Onekaza II**, uy lực cổ xưa của **12 vị Thần Eora** (đặc biệt **Berath**, **Eothas**, **Ondra**, **Rymrgand**, **Wael**, **Woedica**).
4. **Quy chuẩn chính tả & kiểu chữ (Typography):**
   - Mã hóa **UTF-8 NFC** chuẩn trên 100% chuỗi (tuyệt đối không để NFD rời dấu).
   - Đặt dấu thanh kiểu mới thống nhất: **`hóa`**, **`thủy`**, **`tòa`**, **`khóa`**, **`túy`**, **`hòa`**, **`loại`**, **`quả`**.
   - Dùng ngoặc kép tiêu chuẩn **`"..."`** (tuyệt đối không dùng `« ... »`).
   - Dấu chấm/phẩy logic đặt **ngoài** dấu nháy đơn đóng (`'.` / `',`).
   - Không bao giờ chèn ngoặc đơn giải thích tiếng Anh `(Term)` trong `Bản 100` (trừ trường hợp thực sự có chú thích chơi chữ/ngoại ngữ trong bản gốc).
5. **Tách bạch ngôi xưng Giao diện Hệ thống vs. Nhập vai:**
   - **Giao diện hệ thống thuần túy** (Menu, Cài đặt, Hướng dẫn, Thẻ chỉ số/kỹ năng, Tooltip, Bách khoa *Cyclopedia*, Bảng hải chiến/quản lý tàu, Lời dẫn tương tác *Scripted Interactions*): luôn gọi người chơi là **`bạn`**.
   - **Hội thoại, Thoại nền `chatter/`, Nhật ký, Thư từ, Độc thoại nhân vật**: áp dụng nghiêm ngặt Ma trận Xưng hô theo nhân vật, vai vế, giới tính Người Nhìn Hồn (*Watcher* Nam/Nữ) và cờ `HOSTILITY_FLIP` (Mục 3 & 4).

---

### 1.2 Bảng Cấm Dịch Máy & Thay Thế Hán-Việt Rậm (Bắt buộc tuân thủ 100%)

#### A. Các cụm dịch máy CẤM TUYỆT ĐỐI (Hard-Banned MT Calques)
| Cụm CẤM TUYỆT ĐỐI | Lý do cấm | Cách thay thế tự nhiên theo ngữ cảnh |
|---|---|---|
| **`chết tiệt`** | Phụ đề dịch máy sáo rỗng cho *damn / damned / bloody*. | `khốn kiếp`, `chết bầm`, `mẹ kiếp`, `khỉ thật`, `đáng nguyền rủa`, `quỷ tha ma bắt`, `chó chết` (tùy giọng hải tặc, binh sĩ hay quý tộc). |
| **`quái gì`** / **`cái quái`** | Rập khuôn dịch máy cho *what the hell / what on earth*. | `cái gì thế này`, `chuyện gì vậy`, `cái thứ gì`, `mày nói cái đếch gì thế`, `thế quỷ nào`, `chuyện gì đang xảy ra`. |
| **`vị` / `viên`** trước cấp bậc quân đội, hải quân, quý tộc, cảnh vệ | Lỗi dịch máy *a captain / the admiral / the governor / the guard*. | Bỏ thẳng `vị/viên`: viết **`Thuyền trưởng`**, **`Đô đốc`**, **`Hạm trưởng`**, **`Thống đốc`**, **`Đội trưởng`**, **`Sĩ quan`**, **`Lính gác`**, **`Cận vệ`**, **`Hiệp sĩ`**. **Chỉ dùng `vị` cho Thần linh** (*vị thần Berath*, *các vị thần*). |
| Filler dịch từng chữ: **`Thế còn việc... thì sao`**, **`một cách [tính từ]`**, **`Không thể... sao?`**, **`một trăm phần trăm là...`** | Làm câu dài lê thê, mất nhịp nói. | Viết thẳng: *"Còn chuyện... thì sao?"*, bỏ *"một cách"* (dùng thẳng trạng từ/cụm ngắn: *lặng lẽ*, *dứt khoát*, *mỉa mai*), *"Không ... được à?"*, *"Chắc chắn là..."*. |

#### B. Bảng Thay Thế Hán-Việt Nặng / Cổ Phong (Kế thừa PoE 1 + Mở rộng Deadfire)
| Tránh dùng (Hán-Việt nặng / Kiếm hiệp) | **Nên dùng (Tiếng Việt hiện đại sắc gọn)** | Ghi chú ngữ cảnh trong *Deadfire* |
|---|---|---|
| `thiên hạ` / `nhân thế` / `trần thế` / `phàm trần` | **`thế gian`** / **`cõi sống`** / **`đời này`** / **`người trần`** | Dùng *người trần* khi Thần linh nói với phàm nhân; tránh *phàm trần*, *trần thế*. |
| `vạn vật` | **`muôn loài`** / **`mọi thứ`** / **`muôn thứ`** | Kể cả *Deck of Many Things* → **`Bộ Bài Muôn Thứ`**! |
| `thống khổ` / `khổ ải` | **`đau đớn`** / **`nỗi đau`** / **`khổ sở`** / **`dằn vặt`** | Dùng cho lời thoại bi kịch, Xoti, Vatnir, linh hồn lạc lối. |
| `đại họa` / `kiếp nạn` | **`tai họa`** / **`thảm họa`** / **`tai ương`** | Dùng cho cuộc hành trình của Eothas, *Waidwen's Legacy*, bão tố Ukaizo. |
| `hào hoa` / `phong nhã` | **`bóng bẩy`** / **`lịch thiệp`** / **`sang trọng`** | Kể cả phân lớp *Debonaire* → **`Tay Chơi Bóng Bẩy`**! |
| `hồn phách tiêu tán` / `hồn phi phách tán` | **`linh hồn tan rã`** / **`tan biến`** / **`vỡ vụn`** | Trong Eora, linh hồn là *essence* (tinh chất) tuần hoàn qua Bánh xe. |
| `tà ma ngoại đạo` / `yêu nghiệt` | **`tà giáo`** / **`quái vật`** / **`thứ ghê tởm`** / **`kẻ dị giáo`** | Giữ tông kỳ ảo phương Tây thực tế của Eora. |
| `Quán Hồn Giả` / `Thủ Vọng Giả` | **`Người Nhìn Hồn`** (`Bản 100`) / **`Watcher`** (`Bản 50`) | Khóa canon từ PoE 1. |
| `Vô Hồn Nhi` / `Không Hồn Giả` | **`Trẻ Vô hồn`** (`Bản 100`) / **`Hollowborn`** (`Bản 50`) | Khóa canon từ PoE 1. |
| `Linh Hồn Công Học` | **`Hồn thuật`** (`Bản 100`) / **`Animancy`** (`Bản 50`) | Khóa canon từ PoE 1. |
| `bản tọa` / `tại hạ` / `các hạ` / `lệnh tôn` / `tiểu tử` | **`ta`** / **`tôi`** / **`ngài`** / **`ông`** / **`cậu nhóc`** | Tuyệt đối cấm xưng hô kiếm hiệp. |
| `mục quang` / `nhãn thần` | **`ánh mắt`** / **`cái nhìn`** | Lời dẫn hành động trong hội thoại. |
| `huyết sắc` / `huyết hải` / `sát phạt` | **`đỏ máu`** / **`biển máu`** / **`chém giết`** | Tả hải chiến, đấu trường Kazuwari, tộc Rathun. |
| `vẫn lạc` / `bỏ mạng nơi sa trường` | **`chết`** / **`gục xuống`** / **`ngã xuống`** / **`tử trận`** | Chú ý giữ riêng `Death` (trạng thái hệ thống trong Bách khoa) = `Tử vong` theo Canon PoE 1; còn trong hội thoại/văn xuôi dùng `chết`, `ngã xuống`, `thiệt mạng`. |
| `thần thông` / `pháp bảo` / `kỳ trân dị bảo` | **`năng lực`** / **`phép thuật`** / **`cổ vật`** / **`báu vật`** | Không dùng từ vựng tu tiên. |
| `Thủy Chiến Đấu Pháp` / `Hải Đạo` | **`Hải chiến`** / **`Hải tặc`** / **`Thủy thủ đoàn`** | Ngôn ngữ đi biển hiện đại, rõ nghĩa. |
| `Bạo Kích` / `Phủ Phục` / `Trí Mệnh` | **`Chí mạng`** / **`Bị quật ngã`** / **`Chí mạng`** | Khóa canon từ PoE 1. |

---

### 1.3 Bảng Đối Chiếu Thực Chiến (Đạt vs. Chưa đạt trong *Deadfire*)

| Ngữ cảnh | Bản gốc tiếng Anh (`en`) | Chưa đạt (Rậm Hán-Việt / Dịch máy) | **ĐẠT (Đúng chuẩn dự án)** |
|---|---|---|---|
| **Serafen** *(hải tặc Orlan, KHÔNG kiểm duyệt)* | `"You be a scourge of a man, cap, but I'll do your bidding... for now."` *(Fem: `"right hard lass"`)* | *"Ngài là một tai họa của đàn ông, thuyền trưởng, nhưng tôi sẽ làm theo lệnh ngài..."* | **Nam:** *"Anh đúng là thứ tai họa trời đánh đấy, thuyền trưởng, nhưng tôi vẫn nghe lệnh anh... tạm thời là thế."*<br>**Nữ:** *"Cô đúng là ả đàn bà cứng cựa đấy, thuyền trưởng, nhưng tôi vẫn nghe lệnh cô... tạm thời là thế."* |
| **Nữ hoàng Onekaza II** *(uy nghiêm hoàng gia)* | `"This one is a Watcher blessed by Tangaloa. I suspect that many of our questions about Hasongo will soon be answered."` | *"Vị này là một Quán Hồn Giả được Tangaloa ban phước. Ta nghi ngờ rằng nhiều câu hỏi của chúng ta sẽ sớm được trả lời."* | **`Bản 50`:** *"Người này là một Watcher mang dấu ấn Tangaloa. Ta tin nhiều khúc mắc về Hasongo sẽ sớm sáng tỏ."*<br>**`Bản 100`:** *"Người này là một Người Nhìn Hồn mang dấu ấn Tangaloa. Ta tin nhiều khúc mắc về Hasongo sẽ sớm sáng tỏ."* |
| **Fassina** *(tỉnh bơ, giữ từ Vailian)* | `"...Eccosi if I don't leave an optimistic impression. I am glad to have come this far with you, casità."` | *"...Xin lỗi nếu tôi không để lại ấn tượng lạc quan một cách đáng kể. Tôi mừng vì đã đi xa đến thế này với bạn, thuyền trưởng."* | *"...Eccosi nếu tôi chẳng tạo nổi vẻ lạc quan nào. Tôi rất mừng vì đã đi tới tận đây cùng anh, casità."* *(Nữ Watcher: `cùng cô, casità`)* |
| **Cơ chế Deadfire (`Bản 50` vs `Bản 100`)** | `Empower a spell to gain +5 Power Level and +2 Penetration against high Armor Rating targets.` | `Cường hóa một pháp thuật để nhận +5 Cấp Quyền Năng và +2 Phá Giáp lên mục tiêu có Giá Trị Giáp cao.` | **`Bản 50`:** `Empower một phép để nhận +5 Power Level và +2 Penetration trước mục tiêu có Armor Rating cao.`<br>**`Bản 100`:** `Cường hóa một phép để nhận +5 Cấp Sức mạnh và +2 Xuyên giáp trước mục tiêu có Chỉ số Giáp cao.` |

---

## 2. RANH GIỚI TUYỆT ĐỐI GIỮA `Bản 50` VÀ `Bản 100` (KẾ THỪA POE 1 + CƠ CHẾ MỚI DEADFIRE)

Mọi thuật ngữ chính thức đều lấy từ **`THU_VIEN_THUAT_NGU.json`** (đã khóa cứng toàn bộ **1.213 thuật ngữ canon PoE 1**). Cả hai bản đều dùng **100% câu văn, ngữ pháp và giọng thoại tiếng Việt tự nhiên giống hệt nhau**; sự khác biệt nằm hoàn toàn ở bảng đối chiếu dưới đây:

| Nhóm nội dung | Quy tắc **`Bản 50`** (Giữ thuật ngữ tra cứu Wiki/Build EN) | Quy tắc **`Bản 100`** (Việt hóa 100% — Không rậm Hán-Việt) |
|---|---|---|
| **1. Lớp, 60 Phân lớp & 55 Đa lớp (`Classes / Subclasses / Multiclasses`)** | **Giữ nguyên tiếng Anh**: 11 Lớp (`Fighter`, `Rogue`, `Cipher`...), 60 Phân lớp (`Black Jacket`, `Gunhawk`, `Watershaper`, `Harvester of Gaun`, `Steel Garrote`, `Wild Mind`...), **toàn bộ 55 Đa lớp** (`Swashbuckler`, `Holy Slayer`, `Spellblade`, `Shadowdancer`, `Theurge`, `Witch`...), và 12 Nguồn năng lực (`Discipline`, `Rage`, `Guile`, `Zeal`, `Bond`, `Mortification`, `Wounds`, `Focus`, `Phrases`, `Arcane/Faith/Nature Spells`). | **Việt hóa hoàn toàn theo JSON**: 11 Lớp Canon PoE 1 (`Chiến binh`, `Đạo tặc`, `Nhà Tâm thuật`...), 60 Phân lớp (`Áo Khoác Đen`, `Xạ thủ Ưng`, `Người Điều Thủy`, `Người Gặt của Gaun`, `Hội Dây Siết Thép`, `Tâm Trí Hoang Dã`...), **55 Đa lớp** (`Kiếm khách Tự do`, `Sát thủ Thánh lệnh`, `Lưỡi Kiếm Phép`, `Vũ sư Bóng tối`, `Thuật sĩ Linh ca`, `Phù thủy`...), Nguồn năng lực (`Kỷ luật`, `Cơn Thịnh nộ`, `Mưu mẹo`, `Nhiệt tâm`, `Gắn kết`, `Điểm Khổ hạnh`...). |
| **2. Chủng tộc, Phân tộc, Văn hóa & Xuất thân** | **Giữ nguyên tiếng Anh**: 6 tộc chính + phân tộc mới (`Marine Godlike`, `Endings Godlike`, `Storm Folk`), 14 Văn hóa (`Deadfire Archipelago`, `Rauatai`, `Old Vailia`, `Yezuha`...), 25 Xuất thân (`Aristocrat`, `Drifter`, `Mercenary`, `Arcane Apprentice`...). | **Việt hóa phần có nghĩa, giữ tên tộc/vùng sáng tạo**: `Dấu Thần Biển Cả`, `Dấu Thần Tận Thế`, `Dân Bão Tố`, `Quần đảo Deadfire`, `Vailia Cổ`, `Miền Đất Sống`, `Băng Nguyên Trắng`; giữ `Aumaua`, `Orlan`, `Rauatai`, `Yezuha`, `Aedyr`, `Dyrwood`, `Eir Glanfath`, `Naasitaq`, `Readceras`. |
| **3. Thuộc tính, Phòng thủ, 16 Kỹ năng, 10 Tính cách, 5 Hệ phép & 15 Thử thách Thần** | **Giữ nguyên tiếng Anh**: 6 Thuộc tính (`Might`..`Resolve`), 4 Phòng thủ (`Deflection`..`Will`), 16 Kỹ năng (`Alchemy`, `Arcana`, `Athletics`, `Explosives`, `Mechanics`, `Sleight of Hand`, `Stealth`, `Bluff`, `Diplomacy`, `History`, `Insight`, `Intimidate`, `Metaphysics`, `Religion`, `Streetwise`, `Survival`), 10 Tính cách (thêm `Shady`), 5 Hệ phép (`School of Conjuration`..`Transmutation`), 15 Thử thách (`Abydon's Challenge`..`The Ultimate`). | **Việt hóa 100%, 0 trùng tên**: 6 Thuộc tính & 4 Phòng thủ Canon PoE 1; 16 Kỹ năng (`Giả kim`, `Bí thuật`, `Thể lực`, `Thuốc nổ`, `Cơ khí`, `Khéo tay`, `Ẩn nấp`, `Lừa gạt`, `Ngoại giao`, `Lịch sử`, `Thấu hiểu`, `Đe dọa`, `Siêu hình học`, `Tôn giáo`, `Sành đời`, `Sinh tồn`); 10 Tính cách (`Shady` = `Mờ ám`); 5 Hệ phép (`Hệ Triệu hồi / Phù phép / Bùng nổ / Ảo ảnh / Biến đổi`); 15 Thử thách (`Thử thách của Abydon`..`Thử thách Tối thượng`). |
| **4. Cơ chế Chiến đấu mới Deadfire & Chế độ Theo lượt** | **Giữ nguyên tiếng Anh các từ khóa hệ thống**: `Empower`, `Empowered`, `Power Level`, `Power Pool`, `Penetration`, `Armor Rating` (`AR`), `Overpenetration`, `Underpenetration`, `Counter`, `Resistance`, `Weakness`, `Stride`, `Turn-Based Mode`, `Initiative`, `Standard/Free/Cast Action`, `Delay Turn`, `Graze/Hit/Crit/Miss`, 4 Vai trò (`Defender`, `Striker`, `Support`, `Crowd Control`), 5 Mức máu (`Unharmed`, `Healthy`, `Hurt`, `Bloodied`, `Near Death`). | **Việt hóa trọn vẹn**: `Cường hóa`, `Đã cường hóa`, `Cấp Sức mạnh`, `Nguồn Năng lực`, `Xuyên giáp`, `Chỉ số Giáp` (`C.Giáp`), `Xuyên giáp vượt mức`, `Không đủ xuyên giáp`, `Hóa giải`, `Kháng trạng thái`, `Điểm yếu trạng thái`, `Tốc độ di chuyển`, `Chế độ Theo lượt`, `Thứ tự lượt`, `Hành động Chính / Tự do / Niệm phép`, `Hoãn lượt`, `Sượt / Trúng / Chí mạng / Trượt`, `Nguyên vẹn / Khỏe mạnh / Bị thương / Đổ máu / Hấp hối`. |
| **5. 18 Trạng thái bất lợi (`Afflictions`) & 18 Trạng thái tăng cường (`Inspirations`)** | **Giữ nguyên tên tiếng Anh**: `Staggered/Dazed/Stunned`, `Sickened/Weakened/Enfeebled`, `Hobbled/Immobilized/Paralyzed`, `Confused/Charmed/Dominated`, `Distracted/Disoriented/Blinded`, `Shaken/Frightened/Terrified`; `Strong/Tenacious/Energized`, `Fit/Hardy/Robust`, `Quick/Nimble/Swift`, `Smart/Acute/Brilliant`, `Insightful/Aware/Intuitive`, `Steadfast/Resolute/Courageous`; `Body/Mind Afflictions & Inspirations`. **Mô tả tác dụng dịch 100% tiếng Việt.** | **Việt hóa 100% rõ 3 bậc & 0 trùng tên**: `Loạng choạng / Choáng nhẹ / Choáng váng`, `Ốm yếu / Suy yếu / Kiệt sức`, `Tập tễnh / Bị trói chân / Tê liệt`, `Rối loạn / Mê hoặc / Chi phối`, `Phân tâm / Mất phương hướng / Mù lòa`, `Lung lay / Hoảng sợ / Khiếp đảm`; `Mạnh mẽ / Ngoan cường / Sục sôi`, `Cường tráng / Dẻo dai / Vững chãi`, `Nhanh tay / Linh hoạt / Thoăn thoắt`, `Thông minh / Sắc sảo / Kiệt xuất`, `Tinh tường / Cảnh giác / Nhạy bén`, `Kiên định / Quyết đoán / Quả cảm`. |
| **6. Hệ thống Tàu thuyền & Hải chiến (`Naval & Ship`)** | **Giữ nguyên tiếng Anh**: 8 Loại tàu (`Sloop`, `Dhow`, `Voyager`, `Galleon`, `Junk`...), 60 Nâng cấp tàu (`Blackwood Hull`, `Dragonwing Sails`, `Iron Thunderer`, `Royal Bronzer`...), 4 Chỉ số tàu (`Hull Health`, `Sail Health`, `Combat Speed`, `Travel Speed`, `Morale`), 4 Loại đạn (`Cannonball`, `Chainshot`, `Fire`, `Grapeshot`), Vật tư (`Ammunition`, `Medicine`, `Repair Supplies`, `Supply Food`, `Drink`), 9 Vị trí thủy thủ (`Boatswain`, `Helmsman`, `Navigator`, `Cannoneer`...), Lệnh hải chiến (`Full Sail`, `Half Sail`, `Jibe`, `Brace for Impact`, `Board`, `Ram`, `Dive`...). | **Việt hóa trọn vẹn tiếng Việt đi biển hiện đại**: `Tàu Buồm Nhỏ`, `Thuyền Buồm Dhow`, `Tàu Viễn Dương`, `Chiến thuyền Galleon`, `Thuyền Mành Junk`, `Thân Tàu Gỗ Đen`, `Cánh Buồm Cánh Rồng`, `Pháo Sấm Sắt`, `Pháo Đồng Hoàng Gia`, `Độ bền Thân tàu / Cánh buồm`, `Tốc độ giao tranh / hải trình`, `Sĩ khí`, `Đạn cầu sắt / Đạn xích / Đạn lửa / Đạn chùm`, `Thủy thủ trưởng / Người lái tàu / Hoa tiêu / Pháo thủ / Bác sĩ tàu`, `Căng hết buồm / Nửa buồm / Quay mạn tàu / Bám chặt chống va đập / Đổ bộ áp mạn / Húc tàu / Lặn xuống biển`... |
| **7. Địa danh, 7 Thành phố, 17 Khu thành phố, 30 Vùng & 16 Phe phái Deadfire** | **Giữ nguyên tiếng Anh**: `Neketaka`, `Port Maje`, `Dunnage`, `Sayuka`, `Tikawara`, `Splintered Reef`, `Ukaizo`, `Queen's Berth`, `Serpent's Crown`, `Periki's Overlook`, `The Gullet`, `The Sacred Stair`, `The Brass Citadel`, `Delver's Row`, `Fort Deadlight`, `Crookspur`, `Hasongo`, `Poko Kohara Ruins`, `Ori o Koīki`, `Kazuwari`, `The Dead Floe`, `The Defiant`, `Floating Hangman`, `Huana`, `Vailian Trading Company`, `Royal Deadfire Company`, `Príncipi sen Patrena`, `Children of the Dawnstars`, `Watershapers Guild`... | **Dịch hết phần có nghĩa, giữ tên địa danh/conlang không dịch nghĩa**: `Neketaka`, `Cảng Maje`, `Dunnage`, `Sayuka`, `Tikawara`, `Đá Ngầm Vỡ Vụn`, `Ukaizo`, `Bến Nữ Hoàng`, `Vương Miện Rắn`, `Khu Đồi Periki`, `Khu Họng Sâu`, `Bậc Thang Thiêng`, `Thành Đồng Thau`, `Hẻm Đào Ngầm`, `Pháo đài Deadlight`, `Crookspur`, `Hasongo`, `Di tích Poko Kohara`, `Ori o Koīki`, `Kazuwari`, `Tảng Băng Chết`, `Tàu Bất Khuất`, `Tàu Treo Cổ Nổi`, `Huana`, `Công ty Thương mại Vailia`, `Công ty Hoàng gia Deadfire`, `Príncipi sen Patrena`, `Con Cái Sao Mai`, `Hội Điều Thủy`... |
| **8. Từ phổ thông trong lời thoại & Từ mượn Văn hóa (QUAN TRỌNG!)** | **Quy tắc Prose-vs-Stat (BẮT BUỘC):** Trong hội thoại/lời dẫn của `Bản 50`, các **từ phổ thông viết thường** (*"scholar"*, *"champion"*, *"explorer"*, *"merchant"*, *"prestige"*, *"dexterity"*, *"club"*, *"sword"*, *"spells"*, *"captain"*, *"pirates"*, *"crew"*, *"ship"*, *"medicine"*, *"food"*) **PHẢI DỊCH TỰ NHIÊN SANG TIẾNG VIỆT** (*học giả, nhà vô địch, nhà thám hiểm, thương nhân, danh tiếng, sự khéo léo, chùy gỗ, kiếm, phép thuật, thuyền trưởng, hải tặc, thủy thủ, con tàu, thuốc men, thức ăn*) — **CHỈ** giữ tiếng Anh khi chúng là tên chỉ số/lớp/kỹ năng/vật phẩm/cơ chế thực sự! | **Tuyệt đối KHÔNG chèn ngoặc đơn `(Term)`** trong `Bản 100`. **Giữ nguyên mặt chữ từ mượn văn hóa / conlang Eora** trên **CẢ HAI BẢN**: `ekera`, `kea mai`, `Mataru`, `Kuaru`, `Roparu`, `ranga`, `paki takiri`, `azata`, `galohi`, `uahene`, `reika`, `aimico/aimica`, `ac`, `agracima`, `casità`, `cuè`, `eccosi`, `madiccho`, `merla`, `bazzo`, `di verus`, `belfetto`, `vulpinet`, `hazanui`, `ranga nui`, `nui`, `ruquapa`, `kuta bau`, `Ordhjóma`, `ja`, `nae`, `skyt`, `ekkevít`, `Vytmádh`, `gandhur`, `brenthís`, `bathor`, `segroth`, `rekir`, `bîaŵac`, `Adra`. |

---

## 3. QUY TẮC XƯNG HÔ HAI GIỚI (`DefaultText` vs `FemaleText`) & ĐẢO XƯNG HÔ KHI TRỞ MẶT (`HOSTILITY_FLIP`)

### 3.1 Cơ chế `DefaultText` (Watcher Nam) và `FemaleText` (Watcher Nữ) & Vá lỗi `Chatter`
- Engine *Deadfire* lưu hai trường XML song song trong mỗi `<Entry>` của `.stringtable`:
  - **`<DefaultText>`** (`vi100` / `vi50`): Hiển thị khi Người Nhìn Hồn (*Watcher*) là **Nam** (và làm mặc định nếu `<FemaleText>` rỗng).
  - **`<FemaleText>`** (`vi100_fem` / `vi50_fem`): Hiển thị khi Người Nhìn Hồn (*Watcher*) là **Nữ**.
- **Bản gốc tiếng Anh chỉ có `504` dòng khác nhau ở `FemaleText`** (`482` hội thoại + `21` thoại nền `chatter` + `1` `game`), nhưng đồ thị ngữ cảnh đã nhận diện **`6.801` nút nhạy cảm giới tính Watcher** (`watcher_gender_sensitive`).
- **QUY TẮC BẮT BUỘC:**
  1. **Chủ động tách `<FemaleText>` ở CẢ `Bản 50` lẫn `Bản 100`** bất cứ khi nào câu thoại gọi trực tiếp hoặc nhắc ngôi thứ 3 về Watcher bằng từ phân giới tính tiếng Việt (`anh / cô`, `ông / bà`, `chàng / nàng`, `Lãnh chúa / Nữ Lãnh chúa`, `anh bạn / cô bạn`, `thằng nhãi / con ranh`, `aimico / aimica`, `thayn / thaynu`, `lad / lass`).
  2. **Cẩn thận không sửa nhầm giới tính NPC ngôi thứ 3!** Chỉ thay đổi đại từ chỉ **Người Nhìn Hồn (Watcher)** giữa `DefaultText` và `FemaleText`; tuyệt đối giữ nguyên giới tính của NPC khác được nhắc trong câu.
  3. **An toàn 100% lồng tiếng Anh & Vá lỗi `Game.Chatter::GetNodeText`:**
     - Mod C# (`LocalizationPatches.cs`) giữ nguyên `StringTableManager.CurrentLanguage = "english"`, **không chạm `FemaleVersionExists`**, và bảo toàn cơ chế fallback `_fem.wem → .wem` của `ConversationAudioManager.GetConversationVOPath` nên **100% lồng tiếng Anh phát đầy đủ cho cả Watcher Nam lẫn Nữ**.
     - Ngoài ra, code gốc `Game.Chatter::GetNodeText` có lỗi truyền giới tính của NPC nói thay vì giới tính Watcher cho `21/21` dòng chatter có `FemaleText` — mod RAM của ta đã vá định tuyến `chatter/*` sang `StringTableManager.PlayerGender`, nên dịch giả **chủ động tách chuẩn Nam/Nữ Watcher cho cả thoại nền `chatter/`!**

### 3.2 Quy tắc Đảo Xưng Hô khi Trở Mặt (`HOSTILITY_FLIP` — `6.013` nút đã gắn cờ)
Đồ thị ngữ cảnh (`01_extracted/context_packets/*.json`) đã gắn cờ tự động cho toàn bộ **`6.013` nút `HOSTILITY_FLIP`** (`433` `COMBAT_HOSTILE` + `3.376` `REPUTATION_DISPOSITION` + `2.204` `COMPANION_RELATIONSHIP`).
- **Nguyên tắc liền mạch:** Khóa chặt cặp xưng hô `(Speaker → Listener)` xuyên suốt chuỗi hội thoại và chuỗi nối xuyên tệp (`TriggerConversationNode` — `49` chuỗi đa tệp). **KHÔNG bao giờ tự ý nhảy từ `bạn/tôi` hoặc `anh/tôi` sang `mày/tao`** khi chưa có lý do.
- **Chỉ chuyển nhịp dứt khoát khi gặp cờ `HOSTILITY_FLIP` hoặc lựa chọn `[Tấn công]` / `[Đe dọa]` / phản bội công khai:**

| Kiểu nhân vật nói chuyện | Trước `HOSTILITY_FLIP` (Thân / Trung lập) | Sau `HOSTILITY_FLIP` (Thù địch / Chuẩn bị đánh) |
|---|---|---|
| **Hải tặc, lính đánh thuê, dân chợ đen, thảo khấu, nhân vật bỗ bã** *(Serafen, Mirke, Aeldys, Benweth, Iselmyr, Konstanten, Dereo, bọn buôn nô lệ)* | `tôi` – `thuyền trưởng / anh / cô / cậu` | **`tao` – `mày`** (hoặc `thằng khốn` / `con khốn`!) |
| **Quý tộc, Quan chức, Tướng lĩnh, Pháp sư, Hoàng gia** *(Onekaza II, Aruihi, Castol, Alvari, Hazanui Karū, Atsura, Furrante, Aloth, Pallegina, Ydwin, Llengrath, Concelhaut)* | `tôi` / `ta` – `anh / cô / Ngài / thuyền trưởng` | **`ta` – `ngươi`** (lạnh lẽo, cắt đứt lễ nghi!) |
| **12 Vị Thần Eora** *(Berath, Eothas, Ondra, Magran, Woedica, Rymrgand, Wael...)* | `ta` / `chúng ta` – `ngươi` / `Người Nhìn Hồn` *(Eothas/Hylea dịu: `con`)* | **`ta` / `chúng ta` – `ngươi`** (bề trên tuyệt đối, phán xét lạnh lùng) |
| **Lời đáp của Người Nhìn Hồn (Player)** | `tôi` – `anh / cô / ông / bà / Ngài / Bệ hạ / Đô đốc` | **`ta` – `ngươi`** (uy nghiêm / đối đầu đại nhân vật) hoặc **`tao` – `mày`** (cục súc / *Aggressive, Cruel* / đáp trả hải tặc & bọn buôn nô lệ) |

---

## 4. MA TRẬN GIỌNG ĐIỆU & XƯNG HÔ TOÀN DIỆN (*DEADFIRE*)

> **Quy ước đọc bảng:** **M (Nam Watcher)** = `<DefaultText>` | **F (Nữ Watcher)** = `<FemaleText>`. Ký hiệu **`X – Y`** nghĩa là **`X`** = tự xưng của người nói; **`Y`** = cách gọi Watcher. Toàn bộ hồ sơ này được đồng bộ 100% trong `THU_VIEN_THUAT_NGU.json` (`character_pronouns`) và Tab 5 của file Excel.

### 4.1 Toàn bộ 7 Bạn Đồng Hành Chính (tách riêng Aloth & Iselmyr = 8 hồ sơ)

| Nhân vật *(Giới tính / Lớp / Nguồn gốc)* | Giọng điệu, từ vựng & lưu ý đặc thù | Thân thiện (`Friendly`)<br>*(Nam M \| Nữ F)* | Trung lập (`Neutral`)<br>*(Nam M \| Nữ F)* | Thù địch / Căng thẳng (`Hostile`)<br>*(Nam M \| Nữ F)* | Watcher đáp lại *(Thân / Thường / Căng)* |
|---|---|---|---|---|---|
| **1. Edér**<br>*(Nam / Fighter·Rogue / Meadow Folk — Dyrwood, trở lại từ PoE 1)* | Mộc mạc, trung nghĩa, hài hước khô khan đúng chuẩn PoE 1; bạn tri kỷ gắn bó nhất trên tàu *Bất Khuất*, hay giằng xé trước hành động của Eothas. | **M:** `tôi` – `anh / cậu / anh bạn`<br>**F:** `tôi` – `cô / bạn tôi` | **M:** `tôi` – `anh / cậu`<br>**F:** `tôi` – `cô` | **M:** `tôi / tao` – `anh / mày`<br>**F:** `tôi / tao` – `cô / mày` | **Thân/Thường:** `tôi` – `anh / cậu / Edér`<br>**Căng:** `tôi/ta` – `anh/ngươi` |
| **2a. Aloth Corfiser**<br>*(Nam / Wizard·Fighter·Rogue / Wood Elf — Aedyr, trở lại từ PoE 1)* | Quý tộc học giả lịch thiệp, tiết chế, hay tự dằn vặt trách nhiệm, không ưa sự phóng túng. **Tách biệt hoàn toàn với Iselmyr!** | **M:** `tôi` – `anh / cậu`<br>**F:** `tôi` – `cô` | **M:** `tôi` – `anh / Ngài`<br>**F:** `tôi` – `cô / tiểu thư` | **M:** `tôi / ta` – `ngươi`<br>**F:** `tôi / ta` – `ngươi` | **Thân/Thường:** `tôi` – `anh / cậu / Aloth`<br>**Căng:** `tôi/ta` – `anh/ngươi` |
| **2b. Iselmyr**<br>*(Nữ nhân cách Thức tỉnh trong Aloth — thổ ngữ Hylspeak)* | Bỗ bã, ngang tàng, văng tục chợ búa đầy sức sống (*"arse"*, *"shite"*, *"daft"*). **KHÔNG bao giờ làm lịch sự hóa!** | **M:** `tui / chị` – `cậu em / anh bạn`<br>**F:** `tui / chị` – `cô em / bạn hiền` | **M:** `tui / ta` – `anh chàng / cậu`<br>**F:** `tui / ta` – `cô nàng / cô` | **M:** `bà đây / tao` – `mày / thằng khốn`<br>**F:** `bà đây / tao` – `mày / con ranh` | **Thân/Thường:** `tôi` – `cô / chị / Iselmyr`<br>**Căng:** `tôi/tao` – `cô/mày` |
| **3. Pallegina mes Rèi**<br>*(Nữ / Paladin·Fighter·Chanter / Avian Godlike — Vailia, trở lại từ PoE 1)* | Kiêu hãnh, kỷ luật, căm ghét thần linh & sự cuồng tín, cãi nảy lửa với Xoti. Giữ nguyên từ Vailian: `aimico` (M) / `aimica` (F), `ac`, `cuè`, `madiccho`, `merla`, `eccosi`. | **M:** `tôi` – `aimico / anh`<br>**F:** `tôi` – `aimica / cô` | **M:** `tôi` – `anh / Người Nhìn Hồn`<br>**F:** `tôi` – `cô / Người Nhìn Hồn` | **M:** `ta / tôi` – `ngươi`<br>**F:** `ta / tôi` – `ngươi` | **Thân/Thường:** `tôi` – `cô / Pallegina`<br>**Căng:** `tôi/ta` – `cô/ngươi` |
| **4. Xoti**<br>*(Nữ / Priest of Gaun·Monk / Meadow Folk — Readceras)* | Nồng nhiệt, chất phác kiểu gái quê Readceras, sùng kính Eothas/Gaun, hâm mộ Người Nhìn Hồn; nhánh tối trở nên ám ảnh lạnh lẽo hơn. | **M:** `em / tôi` – `anh / Người Nhìn Hồn`<br>**F:** `em / tôi` – `chị / cô / Người Nhìn Hồn` | **M:** `tôi` – `anh / Người Nhìn Hồn`<br>**F:** `tôi` – `cô / Người Nhìn Hồn` | **M:** `tôi / tao` – `anh / mày`<br>**F:** `tôi / tao` – `cô / mày` | **Thân/Thường:** `tôi / anh(chị)` – `cô / em / Xoti`<br>**Căng:** `tôi/ta` – `cô/ngươi` |
| **5. Serafen**<br>*(Nam / Cipher Wild Mind·Barbarian / Wild Orlan — Príncipi)* | Phong trần, giọng hải tặc bạt mạng giàu tiếng lóng và chửi thề phóng khoáng (**KHÔNG kiểm duyệt!**), cực ghét chế độ nô lệ. Gọi Watcher là `thuyền trưởng` (`cap`), Nữ Watcher là `cô em / cô nàng` (`lass`). | **M:** `tôi` – `thuyền trưởng / anh bạn`<br>**F:** `tôi` – `thuyền trưởng / cô em` | **M:** `tôi` – `thuyền trưởng / anh`<br>**F:** `tôi` – `thuyền trưởng / cô` | **M:** `tao` – `mày / thằng khốn`<br>**F:** `tao` – `mày / con khốn` | **Thân/Thường:** `tôi` – `anh / cậu / Serafen`<br>**Căng:** `tao/tôi` – `mày/ngươi` |
| **6. Tekēhu**<br>*(Nam / Watershaper·Stormspeaker / Marine Godlike — Huana)* | Phóng khoáng, hoa mỹ, tự luyến duyên dáng, thích tán tỉnh và pha trò kiểu thần đồng nghệ sĩ; chêm tiếng Huana (`ekera`, `kea mai`, `Ngati`, `Rikuhu`). | **M:** `tôi` – `anh / thuyền trưởng / bạn thương`<br>**F:** `tôi` – `cô / nàng / thuyền trưởng` | **M:** `tôi` – `anh / Người Nhìn Hồn`<br>**F:** `tôi` – `cô / Người Nhìn Hồn` | **M:** `ta / tôi` – `ngươi / anh`<br>**F:** `ta / tôi` – `ngươi / cô` | **Thân/Thường:** `tôi` – `cậu / anh / Tekēhu`<br>**Căng:** `tôi/ta` – `cậu/ngươi` |
| **7. Maia Rua**<br>*(Nữ / Gunhawk·Rogue·Wizard / Coastal Aumaua — Rauatai)* | Em gái của Kana Rua (PoE 1); sắc sảo, kỷ luật nhà binh, hài hước khô khan gọn lỏn như sĩ quan trinh sát đi cùng chim ưng Ishiza. | **M:** `tôi` – `thuyền trưởng / anh`<br>**F:** `tôi` – `thuyền trưởng / cô` | **M:** `tôi` – `thuyền trưởng / anh`<br>**F:** `tôi` – `thuyền trưởng / cô` | **M:** `tôi / tao` – `anh / mày`<br>**F:** `tôi / tao` – `cô / mày` | **Thân/Thường:** `tôi` – `cô / Maia`<br>**Căng:** `tôi/ta` – `cô/ngươi` |

> **Lưu ý Banter giữa 2 Đồng hành (`Listener != Player` — `1.117` dòng banter):** Luôn kiểm tra cặp `Speaker` → `Listener`! Ví dụ: Pallegina và Xoti tranh cãi gay gắt (`tôi – cô`), Edér và Serafen trêu chọc kiểu chiến hữu (`tôi – anh / cậu`), Tekēhu tán tỉnh Maia hoặc cà khịa Pallegina, Aloth giữ lễ nghi ngay cả khi cãi vã. Tuyệt đối không dịch nhầm banter thành nói với Người Nhìn Hồn!

---

### 4.2 Toàn bộ 6 Đồng Hành Phụ (`Sidekicks`)

| Nhân vật *(Giới tính / Lớp / Nguồn gốc)* | Giọng điệu & từ vựng đặc thù | Thân thiện (`Friendly`) *(M \| F)* | Trung lập (`Neutral`) *(M \| F)* | Thù địch (`Hostile`) *(M \| F)* | Watcher đáp lại |
|---|---|---|---|---|---|
| **1. Ydwin**<br>*(Nữ / Cipher·Rogue / Pale Elf — nhà Hồn thuật)* | Lạnh lùng, khô khan, trí thức mỉa mai; bàn chuyện linh hồn và tử thi tỉnh bơ như khoa học thường nhật; nói tiếng Ordhjóma trong *Beast of Winter*. | **M:** `tôi` – `anh / Người Nhìn Hồn`<br>**F:** `tôi` – `cô / Người Nhìn Hồn` | **M:** `tôi` – `anh / Người Nhìn Hồn`<br>**F:** `tôi` – `cô / Người Nhìn Hồn` | `tôi / ta` – `ngươi` | `tôi` – `cô / Ydwin` *(Căng: `tôi/ta – cô/ngươi`)* |
| **2. Konstanten**<br>*(Nam / Skald·Barbarian / Boreal Dwarf — Quán Ngựa Hoang)* | Hào sảng, vui vẻ, suồng sã kiểu anh bạn quán rượu thích mát-xa và mê đọ sức tại Đấu trường Kazuwari. | **M:** `tôi` – `anh bạn / cậu`<br>**F:** `tôi` – `cô bạn / cô` | **M:** `tôi` – `anh / Người Nhìn Hồn`<br>**F:** `tôi` – `cô / Người Nhìn Hồn` | `tao` – `mày` | `tôi` – `anh / cậu / Konstanten` |
| **3. Fassina**<br>*(Nữ / Conjurer·Chanter·Druid / Human — đồ đệ Arkemyr)* | Tỉnh bơ, bi quan hài hước (*deadpan*), ngán việc vặt; chêm tiếng Vailian (`casità` = thuyền trưởng, `eccosi`, `agracima`). | **M:** `tôi` – `casità / anh`<br>**F:** `tôi` – `casità / cô` | **M:** `tôi` – `anh / thuyền trưởng`<br>**F:** `tôi` – `cô / thuyền trưởng` | `tôi / ta` – `ngươi` | `tôi` – `cô / Fassina` |
| **4. Rekke**<br>*(Nam / Fighter·Monk·Barbarian / Storm Folk — Yezuha)* | Thủy thủ lạc tàu từ Yezuha: lúc đầu nói ngoại ngữ/câu rời rạc, sau nói nghiêm trang chân thành, lạc quan mà canh cánh nỗi lo về quê hương; theo tín ngưỡng độc thần. | **M:** `tôi` – `anh / bạn tôi`<br>**F:** `tôi` – `cô / bạn tôi` | **M:** `tôi` – `anh / thuyền trưởng`<br>**F:** `tôi` – `cô / thuyền trưởng` | `tôi / ta` – `ngươi` | `tôi` – `cậu / anh / Rekke` |
| **5. Mirke**<br>*(Nữ / Monk·Rogue·Fighter / Hearth Orlan — Pháo đài Deadlight)* | Cục súc, mê rượu, văng tục hải tặc tự nhiên (**KHÔNG kiểm duyệt!**); gọi Watcher Nam là `anh bạn / cậu` (`lad`), Nữ là `cô nàng / cô em` (`lass`). | **M:** `tôi / tao` – `cậu / anh bạn`<br>**F:** `tôi / tao` – `cô nàng / cô em` | **M:** `tôi` – `anh / thuyền trưởng`<br>**F:** `tôi` – `cô / thuyền trưởng` | **M:** `tao` – `mày / thằng khốn`<br>**F:** `tao` – `mày / con khốn` | `tôi` – `cô / Mirke` *(Căng: `tao/tôi – mày/cô`)* |
| **6. Vatnir**<br>*(Nam / Priest of Rymrgand·Chanter·Rogue / Endings Godlike — DLC BoW)* | Hèn nhát, ba hoa, kịch tính, tự châm biếm cực duyên, hay trốn sau lưng Watcher; gọi Watcher là **`Người Báo Hoàng Hôn`** (`Bản 50`: `Duskspeaker`). | **M:** `tôi / ta` – `Người Báo Hoàng Hôn / anh`<br>**F:** `tôi / ta` – `Người Báo Hoàng Hôn / cô` | **M:** `ta / tôi` – `Người Báo Hoàng Hôn / ngài`<br>**F:** `ta / tôi` – `Người Báo Hoàng Hôn / phu nhân` | `ta / tôi` – `ngươi` | `tôi` – `ông / anh / Vatnir` |

---

### 4.3 Thủ Lĩnh 4 Đại Phe & Các NPC Trọng Tâm Deadfire

| Nhân vật *(Phe phái / Vai trò)* | Giọng điệu đặc trưng | Thân thiện *(M \| F)* | Trung lập *(M \| F)* | Thù địch (`HOSTILITY_FLIP`) *(M \| F)* | Watcher đáp lại |
|---|---|---|---|---|---|
| **Nữ hoàng Onekaza II** *(Huana)* | Uy nghiêm, điềm tĩnh, khôn ngoan sắc bén như bậc quân vương; lối nói *"Ta nói rằng..."*, tiếng Huana `ekera`, `Tangaloa`. | **M:** `ta` – `Người Nhìn Hồn / anh`<br>**F:** `ta` – `Người Nhìn Hồn / cô` | `ta` – `Người Nhìn Hồn / ngươi` | `ta` – `ngươi / kẻ phản bội` | `tôi` – `Bệ hạ / Nữ hoàng` *(Căng: `ta – bà/ngươi`)* |
| **Hoàng tử Aruihi** *(Huana)* | Kiêu kỳ, nóng nảy, khinh thường đám thực dân ngoại bang nhưng hết lòng vì chị gái. | **M:** `ta` – `Người Nhìn Hồn / anh`<br>**F:** `ta` – `Người Nhìn Hồn / cô` | `ta` – `ngươi / kẻ ngoại lai` | `ta` – `ngươi` | `tôi` – `Hoàng tử / ngài` *(Căng: `ta – ngươi`)* |
| **Giám đốc Castol** *(VTC)* | Lịch thiệp, mượt mà kiểu doanh nhân trí thức liều lĩnh, ủng hộ Hồn thuật; chêm `aimico/aimica`, `agracima`. | **M:** `tôi` – `aimico / anh`<br>**F:** `tôi` – `aimica / cô` | **M:** `tôi` – `anh / Người Nhìn Hồn`<br>**F:** `tôi` – `cô / Người Nhìn Hồn` | `tôi / ta` – `ngươi` | `tôi` – `Giám đốc / ông / Castol` |
| **Lueva Alvari** *(VTC)* | Sắc lạnh, tham vọng trần trụi kiểu nữ trùm tư bản Vailia; cười ngọt nhưng đầy dao găm; chêm `aimico/aimica`. | **M:** `tôi` – `aimico / anh`<br>**F:** `tôi` – `aimica / cô` | **M:** `tôi` – `anh / Người Nhìn Hồn`<br>**F:** `tôi` – `cô / Người Nhìn Hồn` | `ta / tôi` – `ngươi` | `tôi` – `bà / Alvari` *(Căng: `ta – bà/ngươi`)* |
| **Đô đốc Karū (`Hazanui Karū`)** *(RDC)* | Thẳng thắn, cục cằn, quyết đoán kiểu nữ tướng hải quân ngậm tẩu thuốc trọng thực lực và kỷ luật sắt. | **M:** `tôi / ta` – `thuyền trưởng / anh`<br>**F:** `tôi / ta` – `thuyền trưởng / cô` | **M:** `ta / tôi` – `Người Nhìn Hồn / anh`<br>**F:** `ta / tôi` – `Người Nhìn Hồn / cô` | `ta / tao` – `ngươi / mày` | `tôi` – `Đô đốc / bà / Hazanui` *(Căng: `ta – ngươi`)* |
| **Atsura** *(Trùm tình báo RDC)* | Mềm mỏng, lịch thiệp, nụ cười ẩn chứa dao găm; gọi Watcher là `[Player Name] Nui, Lãnh chúa / Nữ Lãnh chúa`. | **M:** `tôi` – `[Player Name] Nui / anh`<br>**F:** `tôi` – `[Player Name] Nui / cô` | **M:** `tôi` – `anh / Người Nhìn Hồn`<br>**F:** `tôi` – `cô / Người Nhìn Hồn` | `ta / tôi` – `ngươi` | `tôi` – `ông / anh / Atsura` |
| **Thuyền trưởng Furrante** *(Príncipi — Cựu Huyết)* | Lịch lãm kiểu quý tộc sa cơ nhưng lạnh lùng tàn nhẫn; dùng `aimico/aimica` kể cả lúc đòi móc tim đối phương. | **M:** `tôi` – `aimico / anh / thuyền trưởng`<br>**F:** `tôi` – `aimica / cô / thuyền trưởng` | **M:** `tôi` – `anh / thuyền trưởng`<br>**F:** `tôi` – `cô / thuyền trưởng` | **M:** `ta` – `ngươi / aimico`<br>**F:** `ta` – `ngươi / aimica` | `tôi` – `Thuyền trưởng / ông / Furrante` |
| **Thuyền trưởng Aeldys** *(Príncipi — Tân Huyết)* | Phóng túng, táo bạo, hài hước nguy hiểm kiểu nữ tướng hải tặc tôn thờ tự do tuyệt đối; gọi Watcher là `cưng` (`lovesome`). | **M:** `tôi / chị` – `cưng / anh bạn`<br>**F:** `tôi / chị` – `cưng / cô bạn` | **M:** `tôi` – `cưng / anh`<br>**F:** `tôi` – `cưng / cô` | **M:** `tao` – `mày / thằng khốn`<br>**F:** `tao` – `mày / con khốn` | `tôi` – `cô / Thuyền trưởng / Aeldys` |
| **Quản gia Caed Nua / Llengrath / Concelhaut / Tayn / Bekarna / Benweth / Clario / Dereo / Modwyr / Caretaker** | Bảo toàn 100% giọng điệu PoE 1 (Quản gia gọi `Ngài / Phu nhân`, Llengrath `ta / chúng ta – ngươi`, Concelhaut kiêu căng `ta – ngươi`); NPC mới theo đúng hồ sơ `character_pronouns` trong `THU_VIEN_THUAT_NGU.json`. | Xem chi tiết từng hồ sơ trong `THU_VIEN_THUAT_NGU.json` & Tab 5 Excel. | Xem Tab 5 Excel. | Xem Tab 5 Excel. | Xem Tab 5 Excel. |

---

### 4.4 Toàn bộ 12 Vị Thần Eora (11 Vị Thần PoE 1 + Hóa thân Gaun)

> **Quy tắc chung cho 12 vị Thần:** Các vị Thần hầu hết xưng **`ta`** (hoặc **`chúng ta`** với Berath/Wael) và gọi Watcher là **`ngươi`** / **`Người Nhìn Hồn`** (`Bản 50`: `Watcher`) — trung tính cho cả Nam và Nữ Watcher. **TUYỆT ĐỐI KHÔNG** dùng khẩu khí tiên hiệp (*"Bổn thần"*, *"Phàm phu tục tử"*); giữ chất thần thoại phương Tây uy lực, sâu sắc, sắc gọn.

| Vị Thần | Quyền năng & Tên bản địa Deadfire | Sắc thái giọng văn | Thân / Hài lòng *(M \| F)* | Trung lập *(M \| F)* | Phẫn nộ *(M \| F)* | Watcher đáp lại |
|---|---|---|---|---|---|---|
| **Abydon** | Thần Lò rèn, Công nghiệp, Bền bỉ, Hy vọng | Trầm hùng, kiên định như tiếng búa đe (Canon PoE 1). | `ta` – `ngươi / người phàm` | `ta` – `ngươi / Người Nhìn Hồn` | `ta` – `ngươi` | `tôi` – `Ngài` *(chống: `ta – ngươi`)* |
| **Berath** | Thần Sinh Tử, Chu kỳ, Cánh cửa *(Huana: **Rikuhu / Kohopa & Tangaloa**; Vailia: **Cirono**)* | Lạnh lùng, công bằng, điềm tĩnh không cảm xúc; giao nhiệm vụ Sứ giả truy đuổi Eothas. | `ta / chúng ta` – `ngươi / Sứ giả của ta` | `ta / chúng ta` – `ngươi` | `ta / chúng ta` – `ngươi` | `tôi` – `Ngài` *(chống: `ta – ngươi`)* |
| **Eothas** | Thần Ánh sáng, Tái sinh, Bình minh *(nhập tượng Adra Caed Nua tiến về Ukaizo)* | Ấm áp, vang dội, đầy trắc ẩn nhưng kiên quyết đập vỡ Bánh xe để giải phóng nhân loại. | `ta` – `con / bạn ta / Người Nhìn Hồn` | `ta` – `ngươi / Người Nhìn Hồn` | `ta` – `ngươi` | `tôi / con` – `Ngài` *(đối đầu: `ta – ngươi`)* |
| **Gaun** | Hóa thân Mùa gặt & Cái chết của Eothas *(lưỡi liềm & đèn lồng — Xoti tôn thờ)* | Trầm lắng, hiền hòa mà trang nghiêm như người gặt mùa màng. | `ta` – `con / người` | `ta` – `ngươi` | `ta` – `ngươi` | `tôi / con` – `Ngài` |
| **Galawain** | Thần Săn bắn, Hoang dã *(Deadfire: **Toamowhai** — Ba Khuôn Mặt)* | Gầm gừ, dữ dội, tôn thờ kẻ mạnh và cuộc đi săn (Canon PoE 1). | `ta` – `ngươi / kẻ đi săn` | `ta` – `ngươi` | `ta` – `ngươi / con mồi` | `tôi / ta` – `Ngài / ngươi` |
| **Hylea** | Nữ thần Bầu trời, Làm mẹ, Nghệ thuật *(Huana: **Amira**)* | Dịu dàng, bay bổng, giàu yêu thương nhưng cương quyết (Canon PoE 1). | `ta` – `con / Người Nhìn Hồn` | `ta` – `ngươi / Người Nhìn Hồn` | `ta` – `ngươi` | `tôi` – `Nữ thần / Ngài` |
| **Magran** | Nữ thần Lửa, Chiến tranh, Thử thách *(thờ bởi tộc Rathun)* | Rực lửa, sắc lạnh, khắc nghiệt, giận dữ trước hành động của Eothas (Canon PoE 1). | `ta` – `ngươi / kẻ được thử lửa` | `ta` – `ngươi` | `ta` – `ngươi / kẻ yếu hèn` | `tôi / ta` – `Nữ thần / Ngài / ngươi` |
| **Ondra** | Nữ thần Đại dương, Lãng quên *(Huana: **Ngati**; Nữ Thần Than Khóc)* | Sâu thẳm, u buồn nhưng cuồng nộ như sóng thần bảo vệ bí mật Ukaizo (Canon PoE 1). | `ta` – `ngươi / Người Nhìn Hồn` | `ta` – `ngươi` | `ta` – `ngươi / kẻ đào mồ` | `tôi / ta` – `Nữ thần / Ngài / ngươi` |
| **Rymrgand** | Thần Hư vô, Băng giá *(Quái Thú Mùa Đông — DLC BoW)* | Lạnh băng, chậm rãi, rợn ngợp, coi sự sống là thoáng qua (Canon PoE 1). | `ta` – `ngươi / người trần` | `ta` – `ngươi` | `ta` – `ngươi / hạt bụi` | `tôi / ta` – `Ngài / ngươi` |
| **Skaen** | Thần Nổi loạn ngầm, Oán hận, Mưu kế | Rít nhẹ, hiểm độc, mê hoặc bằng cơn giận dồn nén (Canon PoE 1). | `ta` – `ngươi / Người Nhìn Hồn` | `ta` – `ngươi` | `ta` – `ngươi / kẻ ngu xuẩn` | `tôi / ta` – `ngươi / Ngài` |
| **Wael** | Thần Bí mật, Ảo ảnh, Giấc mơ *(DLC The Forgotten Sanctum)* | Bí hiểm, chơi chữ, đầy nghịch lý mà vẫn sáng nghĩa tiếng Việt (Canon PoE 1). | `ta / chúng ta` – `ngươi` | `ta / chúng ta` – `ngươi` | `ta` – `ngươi` | `tôi / ta` – `Ngài / ngươi` |
| **Woedica** | Nữ thần Luật pháp, Lời thề, Báo thù *(Sách Cháy, Hội Dây Siết Thép)* | Trịch thượng, đanh thép, phán quyết như bậc quân vương cổ đại bị phản bội (Canon PoE 1). | `ta` – `ngươi / kẻ trung thành` | `ta` – `ngươi` | `ta` – `ngươi / kẻ phản nghịch` | `tôi / ta` – `Nữ thần / Ngài / ngươi` |

---

## 5. TỪ MƯỢN VĂN HÓA & NGOẠI NGỮ EORA (GIỮ NGUYÊN MẶT CHỮ Ở CẢ `Bản 50` & `Bản 100`)

Toàn bộ các từ thuộc ngôn ngữ hư cấu của thế giới Eora **được giữ nguyên mặt chữ (đủ dấu đặc biệt `î, ŵ, í, ó, ú, ò, ì, ō, ā, ē, ü, ä, ö`)** trên **CẢ HAI BẢN** để giữ trọn màu sắc quần đảo Deadfire. (Xem danh sách đầy đủ hơn 100 mục ở Tab 8 của file Excel.)

| Ngôn ngữ Eora | Các từ tiêu biểu (Giữ nguyên 100%) | Nghĩa & Lưu ý dịch thuật |
|---|---|---|
| **Huana** | `ekera`, `kea mai`, `Mataru`, `Kuaru`, `Roparu`, `ranga`, `paki takiri`, `azata`, `galohi`, `uahene`, `reika`, `okora mae`, `Mói Gweath`, `Sātahuzi`, `Ori o Koīki` | `Mataru` (chiến binh/tư tế), `Kuaru` (thợ thủ công/thương nhân), `Roparu` (lao động); `ekera` (đúng vậy/quả thật); `kea mai` (cảm ơn); `ranga` (tù trưởng); `azata` (vỏ ốc tiền tệ); `galohi` (đồ ngốc); `uahene/reika` (chị-em gái / anh-em trai). |
| **Vailian** *(VTC & Príncipi)* | `ac`, `ado`, `agracima`, `aimico` / `aimica`, `aimoro` / `aimora`, `apretta` / `aprettare`, `auret augori`, `bazzo` / `bazzos`, `bela`, `belfetto`, `bon piacco`, `calloste`, `casità`, `complanca`, `consuaglo`, `corès`, `cuè`, `derme o`, `desgant`, `di verus`, `duc`, `eccosi`, `fentre`, `fìnoma`, `frero`, `gellarde`, `gliente`, `guono`, `haemneg`, `ilo`, `madiccho`, `merla`, `nasenale`, `ne`, `parfitto`, `per complanca`, `perguono`, `pire` / `pires`, `postenago` / `postenaga`, `prínciponet`, `rène`, `sciòderie`, `sérre`, `sientere`, `suolenet`, `tella`, `temorina`, `tonderie`, `vaccil`, `vellico`, `vengiatta`, `vidòrio`, `vielo`, `vulpinet` | **Đính chính quan trọng từ Deadfire `cyclopedia:398`:** `casità` trong Deadfire nghĩa là **`thuyền trưởng`** (Fassina gọi Watcher)! Chú ý chia giới tính `aimico` (Nam) / `aimica` (Nữ), `aimoro` / `aimora`, `postenago` / `postenaga` giữa `DefaultText` và `FemaleText`! |
| **Rauataian** *(RDC)* | `hazanui`, `ranga nui`, `nui`, `ruquapa`, `kuta bau`, `nekai`, `Tanvii ora Toha` | `hazanui` (đô đốc), `ranga nui` (hoàng đế Rauatai), `nui` (hậu tố kính trọng đặt sau tên, vd `[Player Name] Nui`), `ruquapa` (cận vệ tinh nhuệ), `kuta bau` (câu chửi thề). *(Riêng `Rough country` = `Xứ Đá Gió`, `Trencher` = `Dân Đào Mương`, `Scrambleroot` = `Cỏ Rễ Trôi` là tiếng lóng tiếng Anh dịch nghĩa ở `Bản 100`!)* |
| **Ordhjóma** *(Tiên Trắng Glamfellen — DLC BoW)* | `Ordhjóma`, `Glamfellen`, `ja`, `nae`, `hájo`, `dhakklát` / `dhakklátur`, `gótvadhja` / `gótvadhjur`, `fejin haemkamür`, `ástin mín`, `ekkevít`, `skír hrél`, `gandhur`, `skyt`, `Vytmádh` | Ngôn ngữ vùng Băng Nguyên Trắng (Ydwin, Vatnir, dân Tiền đồn Báo Điềm). `Vytmádh` = Hàm Trắng; `gandhur` = cận vệ đền thờ; `skyt` = chửi thề. |
| **Rathun / Glanfathan / Eld Aedyran / Hylspeak / Ixamitl** | `brenthís`, `bathor`, `segroth`, `rekir`; `estramor`, `bîaŵac`, `brîshalgwin`, `delemgan`, `pŵgra`, `mênpŵgra`, `cean gŵla`; `thayn` / `thaynu`, `fercönyng`, `gréf`, `pand` / `pands`, `ducs`; `Hylspeak`, `Sceltrfolc`, `Aptapo`, `Enutanik`, `Pargrun`, `Nalpazca`, `Nilkzenze` | Giữ đúng dấu mũ/chữ đặc biệt. Chia `thayn` (Nam) / `thaynu` (Nữ). |

---

## 6. CHÍNH SÁCH BẢO TOÀN TOKEN, THẺ TMP, QUY TẮC 7 DÒNG BLACK JACKET & 33 BẤT THƯỜNG CORPUS GỐC

Toàn bộ danh mục dưới đây được kiểm chứng trực tiếp từ IL của `Assembly-CSharp.dll` và quét 100% corpus trong `01_extracted/protected_tokens_inventory.json`. Bộ kiểm định `validate_shard.py` và Cổng QA 2 sẽ **TỪ CHỐI NGAY** mọi bản dịch làm sai lệch các token này.

### 6.1 Toàn bộ 63 Tham số Định dạng C# (`{...}` — TUYỆT ĐỐI KHÔNG DỊCH / KHÔNG XÓA)
- **Tham số chỉ số cơ bản:** `{0}`, `{1}`, `{2}`, `{3}`, `{4}`, `{5}`, `{7}` (được phép đảo vị trí `{0}`/`{1}` cho xuôi ngữ pháp tiếng Việt, nhưng **phải bảo toàn đủ tập chỉ số**).
- **Tham số số định dạng thời gian:** `{2:###0}`, `{3:00}`, `{4:00}` (`game/gui:1914`).
- **Tham số hiệu ứng & chỉ số Deadfire (giữ nguyên 100% hoa/thường & dấu hai chấm):**
  - `{0:value}`, `{0:Value}`, `{0:value:percent}`, `{0:Value:Percent}`, `{0:value:percentbonus}`, `{0:Value:PercentBonus}`, `{0:value:bonuspercentbonus}`, `{0:Value:InvertPercentBonus}`, `{0:value:straight}`, `{0:Value:Straight}`, `{0:value:duration}`, `{0:Value:Duration}`, `{0:Value:DurationBonus}`, **`{0:Value:DurationBonusTurnBased}`**, `{0:Value:DamageProc}`
  - `{0:extravalue}`, `{0:extravalue:percent}`, `{0:ExtraValue:Percent}`, `{0:ExtraValue::Percent}` *(chú ý 2 dấu `::` nguyên bản ở `game/gui:1952`!)*, `{0:extravalue:percentbonus}`, `{0:ExtraValue:PercentBonus}`, `{0:extravalue:bonuspercentbonus}`, `{0:extravalue:straight}`, `{0:ExtraValue:straight}`, `{0:extravalue:duration}`, `{0:ExtraValue:Duration}`, `{0:ExtraValue:Distance}`
  - `{0:triggercount}`, `{0:triggervalue}`, `{0:triggervalue:straight}`, `{0:triggervalue:percent}`, `{0:triggervalue:bonuspercentbonus}`, `{0:triggervalue:duration}`, `{0:interval}`, `{1:Interval}`, `{0:interval:duration}`
  - `{0:Name}`, `{1:Name}`, `{0:skill}`, `{0:AfflictionType}`, `{0:Keyword}`, `{0:DamageType}`, `{0:damagetype}`, `{0:Class}`, `{0:ClassTitle}`, `{0:Class:Pool}`, `{0:CharacterLevel}`, `{0:Equippable}`, `{0:Race:Plural}`, `{0:WeaponType}`, `{0:statuseffects}`, **`{0:OverboardCrewMember}`** (`game/shipduel:24`).

### 6.2 Toàn bộ 44 Token Ngoặc Vuông Engine (`[...]` — CẤM DỊCH BÊN TRONG)
| Nhóm IL Engine | Danh sách token chính xác (Giữ nguyên 100%) |
|---|---|
| **`Conversation.ReplacePlayerTokens`** | `[Player Name]`, `[Player Animal Companion]`, `[Player Race]`, `[player race]`, `[Player Subrace]`, `[player subrace]`, `[Player Class]`, `[player class]`, `[Player Culture]`, `[player culture]`, `[Player Background]`, `[player background]`, `[Player Deity]`, `[Player Paladin Order]`, `[Player Ship]` |
| **`Conversation.ReplaceTokens`** | `[Slot 0]`, `[Slot 1]`, `[Slot 2]`, `[Slot 3]`, `[Slot 4]`, `[Slot 5]`, `[SkillCheck 0]`, `[SkillCheck 1]`..`[SkillCheck 5]`, `[Specified 0]`, `[Specified 1]`, `[Specified 2]`, `[Specified 3]`, `[Specified 4]`, `[Specified 5]`, `[Interaction Ability]`, `[NPCBacker]`, `[God_Boon]` |
| **`ShipDuelManager.ReplaceTokens`** | `[ShipDuel_Player]`, `[ShipDuel_PlayerShip]`, `[ShipDuel_PlayerFullSailDist]`, `[ShipDuel_PlayerHalfSailDist]`, `[ShipDuel_Opponent]`, `[ShipDuel_OpponentShip]`, `[ShipDuel_SurrenderCost]`, `[ShipDuel_CloseToBoardCost]`, `[ShipDuel_FleeChance]`, `[ShipDuel_BraceChance]` |
| **`OrlansHead.ReplaceTokens`** | `[OrlansHeadGame_PlayerLastResult]`, `[OrlansHeadGame_PlayerLastScore]`, `[OrlansHeadGame_PlayerTotalScore]`, `[OrlansHeadGame_OpponentLastResult]`, `[OrlansHeadGame_OpponentLastScore]`, `[OrlansHeadGame_OpponentTotalScore]` |
| **`Dozens.ReplaceTokens`** | `[DozensGame_LastPlayerRollNums]`, `[DozensGame_LastOpponentRollNums]`, `[DozensGame_LastPlayerRollDesc]`, `[DozensGame_LastOpponentRollDesc]`, `[DozensGame_PlayerFinalDesc]`, `[DozensGame_OpponentFinalDesc]` |
| **`Glossary.ReplaceWildcards`** | `[Graze Min Roll]`, `[Hit Min Roll]`, `[Crit Min Roll]`, `[Miss Max Roll]`, `[Graze Max Roll]`, `[Hit Max Roll]` |

> **Phân biệt bắt buộc:** Các ngoặc vuông **hành động hội thoại** (`[Leave]`, `[Attack]`, `[Lie]`, `[Intimidate]`, `[Send [Slot 0] ahead.]`) **PHẢI DỊCH** phần chữ bên ngoài và **GIỮ NGUYÊN** token bên trong (`[Cử [Slot 0] đi trước.]`).

### 6.3 Toàn bộ 27 Họ Thẻ Rich-Text TMP (`<...>`) & Chính sách `<link="neutralvalue://...">`
1. **Thẻ định dạng & biểu tượng (giữ nguyên thẻ mở/đóng cân bằng):**
   - `<b>...</b>`, `<i>...</i>`, `<ispeech>...</ispeech>` *(thoại vang trong đầu/hồn)*, `<g>...</g>` *(ép gắn link Glossary)*, `<xg>...</xg>` *(chặn gắn link Glossary — rất quan trọng để tránh tự gắn link sai!)*, `<indent=...>...</indent>` *(vd `<indent=2.5em>`)*, `<color=...>...</color>` *(vd `<color="red">`)*, `<#RRGGBB>...</color>`, `<voffset=...>...</voffset>`, `<size=...>...</size>`, `<sprite=...>` *(vd `<sprite="Inline" name="..." tint=1>`)*.
2. **Thẻ `<link>` URI MỜ (TUYỆT ĐỐI KHÔNG DỊCH URI BÊN TRONG):**
   - `<link="glossary://...">...</link>`
   - `<link="stringtooltip://...">...</link>`
   - `<link="gamedata://...">...</link>`
   - `<link="https://...">...</link>` (hoặc `<link=https://...>`)
   - *Quy tắc:* Giữ nguyên 100% URI bên trong dấu ngoặc kép; chỉ dịch văn bản hiển thị nằm giữa `<link="...">` và `</link>` (nếu là từ tiếng Anh cần dịch).
3. **CHÍNH SÁCH ĐẶC BIỆT CHO `<link="neutralvalue://...">` (`24` vị trí chú giải ngoại ngữ Eora khi rê chuột):**
   - Các thẻ `<link="neutralvalue://...">` chứa **chú thích nghĩa hiện lên khi người chơi rê chuột vào câu nói tiếng Huana / Vailian / Ordhjóma / Rauataian / Eld Aedyran / Ixamitl / Engwithan / Lembur**!
   - **Quy tắc bắt buộc:**
     1. **Giữ nguyên** phần khung `<link="neutralvalue://` và dấu đóng `">`, giữ nguyên nhãn ngôn ngữ (`Huana:`, `Vailian:`, `Ordhjóma:`, `Rauataian:`, `Eld Aedyran:`, `Ixamitl:`, `Engwithan:`, `Lembur:`).
     2. **Dịch tự nhiên sang tiếng Việt phần giải nghĩa tiếng Anh bên trong URI** để người chơi Việt rê chuột vào hiểu ngay!
     3. **Giữ nguyên 100% câu ngoại ngữ gốc hiển thị giữa `<link=...>...</link>`!**
   - **Ví dụ mẫu chuẩn:**
     - Gốc: `<link="neutralvalue://Huana: Sorry, 'sister.'">"Okora mae, 'uahene.'</link>`
     - Đạt: `<link="neutralvalue://Huana: Xin lỗi nhé, 'chị gái'.">"Okora mae, 'uahene.'</link>` *(dấu chấm đặt ngoài nháy đơn đóng theo chuẩn tiếng Việt; giữ nguyên nguyên văn tiếng Huana hiển thị)*
     - Gốc: `<link="neutralvalue://Vailian: I hope your ship sinks, little shit.">"Peri chue na tuor nau bassenderi, merlanet."</link>`
     - Đạt: `<link="neutralvalue://Vailian: Mong tàu mày chìm nghỉm luôn đi, đồ ranh con khốn nạn.">"Peri chue na tuor nau bassenderi, merlanet."</link>`
     - **Trường hợp đặc biệt (câu giải thích không có nhãn `Ngôn ngữ:`):** `conversations/lax02_01_iceberg_dungeon/lax02_02_cv_frozen_guardian:80` dùng `<link="neutralvalue://An Ordhjóma term you understand to refer to a kind of temple guard.">gandhur</link>` → dịch cả câu giải nghĩa sang tiếng Việt (`<link="neutralvalue://Một từ tiếng Ordhjóma mà bạn hiểu là chỉ loại cận vệ đền thờ.">gandhur</link>`) và giữ nguyên chữ `gandhur`.

### 6.4 Quy Tắc Cấu Trúc 7 Dòng `\n` Của Phân Lớp Black Jacket (`ApplyTacticalStringFixups`)
> **CẢNH BÁO ENGINE:** Khi bật Chế độ Theo lượt (*Turn-Based Mode*), hàm `Game.StringTableManager::ApplyTacticalStringFixups()` (và bản sao trong `LocalizationPatches.cs` của ta) chạy **vô điều kiện** `ReplaceSubclassBonusLine` lên **`game/gui:5250`** và **`game/abilities:5168`** bằng chuỗi **`game/abilities:5160`**.
- Engine cắt chuỗi theo ký tự `\n` (`lines = text.Split('\n')`), yêu cầu **`lines.Length >= 7`**, rồi thay thế trực tiếp **`lines[2]`** (dòng trống/dòng số 3 tính từ 1) — hay chính xác hơn là kiểm tra vị trí dòng bonus chuyển vũ khí — bằng nội dung của `game/abilities:5160`.
- **Cấu trúc 7 dòng BẮT BUỘC phải bảo toàn chính xác số lượng `\n` (6 ký tự `\n` = 7 dòng) trên cả `game/gui:5250` và `game/abilities:5168`:**
  - Dòng 1: `<b>Điểm mạnh</b>` *(gốc: `<b>Bonus</b>`)*
  - Dòng 2: `Bắt đầu với thêm một Bộ Vũ khí và Thông thạo Vũ khí.`
  - Dòng 3: *(dòng trống `""` — đúng cấu trúc gốc!)*
  - Dòng 4: `Đổi vũ khí là Hành động Tự do.` *(Bản 50: `Đổi vũ khí là Free Action.`)*
  - Dòng 5: *(dòng trống `""`)*
  - Dòng 6: `<b>Điểm yếu</b>` *(gốc: `<b>Penalty</b>`)*
  - Dòng 7: `Khả năng <xg>Hồi nhịp</xg> liên tục kém hiệu quả hơn.` *(Bản 50: `Constant <xg>Recovery</xg> kém hiệu quả hơn.`)*
- Và **`game/abilities:5160`** dịch gọn 1 dòng không có `\n`: `Giảm hình phạt Thứ tự lượt khi đổi vũ khí.` *(Bản 50: `Giảm hình phạt Initiative khi đổi vũ khí.`)*

### 6.5 Danh Mục Toàn Bộ 33 Khóa Bất Thường Trong Corpus Gốc Vanilla (`protected_tokens_inventory.json`)
Trong bản gốc tiếng Anh của Obsidian tồn tại đúng **`33` khóa duy nhất (`39` bản ghi thuộc `11` dạng lỗi nhỏ)**. Các dịch giả và `validate_shard.py` áp dụng chính sách xử lý minh bạch sau:

| Dạng bất thường (Số bản ghi) | Danh sách chính xác các khóa trong corpus gốc | Chính sách xử lý khi Việt hóa |
|---|---|---|
| **1. Thẻ `<b>` đóng nhầm hoặc thiếu đóng (`7`)** | `quests/03_neketaka_vailian_district/03_qst_rival_houses:20003`, `quests/07_neketaka_temple_district/07_qst_eulogy:3`, `quests/09_port_maje/09_qst_erol_is_missing:20002` *(kèm `</a>`)*, `quests/lax03_forgotten_sanctum/lax03_qst_02_tayn_01:5`, `quests/xx_principi_faction_questline/fct_qst_principi_deadlight:20002` *(kèm `</b.`)*, `quests/xx_principi_faction_questline/fct_qst_principi_deadlight:20016`, `quests/xx_vtc_faction_questline/fct_qst_vtc04_slavers:5` | **CHỦ ĐỘNG SỬA SẠCH THÀNH CẶP `<b>...</b>` CÂN BẰNG** để TextMeshPro không bị lỗi in đậm tràn khung nhật ký! (Loại bỏ thẻ lỗi `</a>` và `</b.` thành `</b>`.) |
| **2. Thẻ `</i>` thừa không có thẻ mở (`2`)** | `conversations/05_neketaka_artisans_district/05_si_circle_of_archmagi:140`, `conversations/10_magrans_teeth/10_si_eothas_saves_you:54` | Bỏ thẻ `</i>` thừa (hoặc giữ nguyên không gây lỗi hiển thị; `validate_shard.py` cho phép dọn sạch thành văn bản chuẩn không lỗi TMP). |
| **3. Thẻ `<xg>` thiếu đóng (`1`)** | `conversations/13_fort_deadlight/13_cv_benweth:53` (`<xg>survivor<xg>`) | **SỬA THÀNH `<xg>...</xg>` CÂN BẰNG!** |
| **4. Thẻ `<link>` thiếu thẻ đóng `</link>` (`1`)** | `conversations/re_scripted_interactions/re_si_ship_combat:312` | **Đóng đủ `</link>`** quanh cụm `[Đầu hàng.]` (giữ nguyên `<link="glossary://GlossaryEntry_Action_Surrender"><sprite="Inline" name="ic_ship_surrender" tint=1>`). |
| **5. Thiếu dấu ngoặc kép đóng `"` trong thuộc tính `<link="...>` (`10`)** | `conversations/17_dunnage/17_cv_principi_boss_portmaje_shallows:162`, `conversations/companions/companion_cv_xoti_intro_pm:3`, `conversations/lax03_forgotten_sanctum/lax03_01_cv_llengrath:174`, `conversations/lax03_forgotten_sanctum/lax03_01_cv_llengrath:175`, `conversations/lax03_forgotten_sanctum/lax03_01_cv_llengrath:197`, `conversations/lax03_forgotten_sanctum/lax03_01_cv_llengrath:432`, `conversations/lax03_forgotten_sanctum/lax03_01_cv_llengrath:596`, `conversations/lax03_forgotten_sanctum/lax03_01_cv_llengrath:597`, `conversations/re_scripted_interactions/ghost_ship_encounter/re_cv_ghost_ship_captain_encounter:2`, `conversations/re_scripted_interactions/ghost_ship_encounter/re_si_ghost_ship_resolution:5` | **Đóng đủ dấu `">` chuẩn cú pháp TMP** (`<link="stringtooltip://tooltips/15">`, `<link="neutralvalue://Vailian: ...">`) để tooltip hoạt động trọn vẹn! |
| **6. Dấu `}` thừa trong chuỗi status effect (`1`)** | `game/statuseffects:138` (`(max {0:value} AR})`) | **Xóa dấu `}` thừa** sau `AR` (`tối đa {0:value} Chỉ số Giáp` / `AR`), **GIỮ NGUYÊN `{0:extravalue}` và `{0:value}`!** |
| **7. Token engine viết sai chính tả trong gốc (`7`)** | `conversations/lax02_01_iceberg_dungeon/lax02_01_si_iceberg_03_narrowledge:32`, `conversations/lax02_01_iceberg_dungeon/lax02_01_si_iceberg_03_narrowledge:34` (`[Skillcheck 0]` chữ `c` thường); `conversations/re_scripted_interactions/re_si_campsite_monsters:39`, `conversations/re_scripted_interactions/re_si_campsite_monsters:53` (`[Specified0]` thiếu dấu cách); `game/interactables:480` (`{ShipDuel_PlayerShip}`) | Giữ nguyên token đúng như bản gốc (hoặc chuẩn hóa `[SkillCheck 0]` / `[Specified 0]` chỉ khi khớp danh sách whitelist của `validate_shard.py`; mặc định **giữ nguyên y hệt bản gốc** ở `game/interactables:480` vì là mã nội bộ). |
| **8. Placeholder chưa điền của dev (`3`)** | `conversations/lax02_01_iceberg_dungeon/lax02_01_si_iceberg_03_narrowledge:32`, `conversations/lax02_01_iceberg_dungeon/lax02_01_si_iceberg_03_narrowledge:34`, `conversations/lax02_01_iceberg_dungeon/lax02_01_si_iceberg_03_narrowledge:36` (`<Ice pick item name>`, `<Ice pick weapon name>`) | Nhánh cắt/chưa hoàn thiện trong gốc; dịch tự nhiên thành `chiếc cuốc phá băng` (hoặc giữ nguyên nếu được đánh dấu dev-placeholder trong whitelist). |
| **9. Ngoặc vuông hành động `[...]` thiếu đóng/mở (`5`)** | `conversations/03_neketaka_vailian_district/03_vd_debug_guy:3`, `conversations/04_neketaka_palace_district/04_cv_debug_courtier:33`, `conversations/lax02_01_iceberg_dungeon/baldywn/lax02_companion_cv_baldywn_main:34`, `conversations/lax02_01_iceberg_dungeon/lax02_01_si_iceberg_03_narrowledge:8`, `conversations/lax02_01_iceberg_dungeon/lax02_01_si_iceberg_03_narrowledge:15` | **Đóng/mở đủ cặp `[...]`** cho mượt mắt người chơi (nhất là 3 dòng cốt truyện ở *Beast of Winter*; giữ nguyên `[SkillCheck 0]` bên trong!). |

---

## 7. BẤT BIẾN ENGINE: 435 MỤC GLOSSARY TỰ GẮN LINK (`0` TRÙNG LẶP TRÊN CẢ `Bản 50` & `Bản 100`)

Khi khởi chạy hoặc đổi ngôn ngữ (`OnLanguageChanged`), `Game.Glossary::BuildEntries()` nạp **`435` mục `AutomaticallyAddLinks == true`** lấy từ **2 bảng**: **`321` mục từ `game/cyclopedia`** + **`114` mục từ `game/gui`**. Nếu có **bất kỳ 2 mục nào trong 435 mục này trùng tên nhau (không phân biệt hoa/thường)**, engine sẽ in cảnh báo đỏ ngay trên màn hình game: `Duplicate glossary entry`!

### Các cụm bẫy trùng tên đã được tách sạch 100% trong `THU_VIEN_THUAT_NGU.json` (`glossary_autolink_435`):
1. **8 cặp Số ít vs Số nhiều của `Affliction` (`cyclopedia:843..850` vs `686..759`):**
   - `Body Affliction` (`Bất lợi Cơ thể`) ≠ `Body Afflictions` (`Các Bất lợi Cơ thể`)
   - `Mind Affliction` (`Bất lợi Tinh thần`) ≠ `Mind Afflictions` (`Các Bất lợi Tinh thần`)
   - `Might/Constitution/Dexterity/Intellect/Perception/Resolve Affliction` (`Bất lợi ...`) ≠ `... Afflictions` (`Các Bất lợi ...`)
2. **3 cặp Số ít vs Số nhiều của `Inspiration` (`gui:2481`, `cyclopedia:1109, 1112` vs `688, 1107, 1110`):**
   - `Inspiration` (`Trạng thái tăng cường`) ≠ `Inspirations` (`Các Trạng thái tăng cường`)
   - `Body/Mind Inspiration` (`Tăng cường Cơ thể / Tinh thần`) ≠ `Body/Mind Inspirations` (`Các Tăng cường Cơ thể / Tinh thần`)
3. **Các cặp Động từ / Tính từ / Phân từ / Số nhiều dễ đụng nhau:**
   - `Crit` (`Chí mạng`) ≠ `Critical Hit` (`Đòn chí mạng`) ≠ `Critical Hits` (`Các đòn chí mạng`) ≠ `Critically Hit` (`Bị đánh chí mạng`) ≠ `Crits` (`đánh chí mạng`)
   - `Graze` (`Sượt`) ≠ `grazes` (`đánh sượt`); `Hit` (`Trúng`) ≠ `Hits` (`đánh trúng`); `Miss` (`Trượt`) ≠ `misses` (`đánh trượt`)
   - `Charm` (`Gây mê hoặc`) ≠ `Charmed` (`Mê hoặc`); `Confuse` (`Gây rối loạn`) ≠ `Confused` (`Rối loạn`); `Paralyze` (`Gây tê liệt`) ≠ `Paralyzed` (`Tê liệt`)
   - `Terrify` (`Gây khiếp đảm`) ≠ `Terrifying` (`Đáng khiếp đảm`) ≠ `Terrified` (`Khiếp đảm`)
   - `Empower` (`Cường hóa`) ≠ `Empowered` (`Đã cường hóa`); `Power Level` (`Cấp Sức mạnh`) ≠ `Power Levels` (`Các Cấp Sức mạnh`)
   - `Engage` (`Giữ chân`) ≠ `Engaged` (`Bị giữ chân`) ≠ `Engagement` (`Giữ chân cận chiến`)
   - `Interrupt` (`Ngắt đòn`) ≠ `Interrupted` (`Bị ngắt đòn`); `Flanked` (`Bị kẹp sườn`) ≠ `Flanking` (`Kẹp sườn`)
   - `Corrode` (`Ăn mòn`) ≠ `Corrosive` (`Tính ăn mòn`); `Injury` (`Vết chấn thương`) ≠ `Injuries` (`Chấn thương`)
   - `Soulbound` (`Gắn hồn`) ≠ `Soulbound Item` (`Vật phẩm Gắn hồn`); `Food` (`Thức ăn`) ≠ `Supply Food` (`Lương thực tàu`)
   - `Aedyran Empire` (`Đế chế Aedyr`) ≠ `Aedyran` (`Người Aedyr`); `Vailian Republics` (`Cộng hòa Vailia`) ≠ `Vailian` (`Người Vailia`)
   - **3 nhãn Turn-Based ẩn (`gui:5175..5177`):** `Free` (`Tự do`), `Standard` (`Tiêu chuẩn` — tránh dùng chữ `"Chính"` đơn lẻ để không tự gắn link vào từ thường trong hội thoại!), `Cast` (`Niệm phép`).
   - **6 ký hiệu viết tắt (`gui:223..228`):** `Acc.` (`C.Xác.`), `AR` (`C.Giáp`), `Def.` (`Gạt.`), `Fort.` (`Chịu.`), `Ref.` (`Phản.`), `Hlth.` (`S.Lực.`).
   - **Bảo toàn tên riêng ngắn cho AutoLink (`Case-Sensitive` / danh từ riêng):** `Wahaki` (`cyclopedia:338`), `Darcozzi` (`cyclopedia:407`), `Fonferrus` (`cyclopedia:772`) giữ nguyên tên riêng không thêm tiền tố *Bộ tộc / Gia tộc / Tàu* vào tiêu đề Glossary để engine tự gắn link chuẩn trên 100% câu văn (*người Wahaki, Hiệp sĩ nhà Darcozzi, con tàu Fonferrus*).
   - **Lưu ý đối chiếu khóa `(table_key, entry_id)` & khác biệt PoE 1 → Deadfire:** Có đúng 1 mục gốc chứa khoảng trắng thừa ở cuối (`game/cyclopedia:1029` `'Ekkevít '`) — `validate_shard.py` phải đối chiếu theo `(table_key, entry_id)`. Ngoài ra lưu ý `Steadfast` (`cyclopedia:742` = `Kiên định`, Tăng cường Bản lĩnh bậc 1, khác thanh kiếm Gắn hồn ở PoE 1) và `Combat Speed` (`gui:3615` = Tốc độ giao tranh của tàu trong hải chiến).
   - **Bảo toàn tên riêng ngắn cho AutoLink (`Case-Sensitive` / danh từ riêng):** `Wahaki` (`cyclopedia:338`), `Darcozzi` (`cyclopedia:407`), `Fonferrus` (`cyclopedia:772`) giữ nguyên tên riêng không thêm tiền tố *Bộ tộc / Gia tộc / Tàu* vào tiêu đề Glossary để engine tự gắn link chuẩn trên 100% câu văn (*người Wahaki, Hiệp sĩ nhà Darcozzi, con tàu Fonferrus*).
   - **Lưu ý đối chiếu khóa `(table_key, entry_id)` & khác biệt PoE 1 → Deadfire:** Có đúng 1 mục gốc chứa khoảng trắng thừa ở cuối (`game/cyclopedia:1029` `'Ekkevít '`) — `validate_shard.py` phải đối chiếu theo `(table_key, entry_id)`. Ngoài ra lưu ý `Steadfast` (`cyclopedia:742` = `Kiên định`, Tăng cường Bản lĩnh bậc 1, khác thanh kiếm Gắn hồn ở PoE 1) và `Combat Speed` (`gui:3615` = Tốc độ giao tranh của tàu trong hải chiến).

---

## 8. QUY TRÌNH DỊCH ĐỒ THỊ NGỮ CẢNH & CHECKLIST KIỂM DUYỆT `/swarm` (`gemini-4-neon-xhigh`)

1. **Khóa cứng mô hình & Nghiêm cấm gian lận:** Mọi Translator & Verifier trong `/swarm` chạy ở **Gemini 4 Neon Extra High (`gemini-4-neon-xhigh`)**; tuyệt đối cấm dùng script dịch tự động/regex/API dịch máy.
2. **Đọc đủ 7 trường ngữ cảnh trong `01_extracted/context_packets/`:** `Speaker` (100% đã phân giải `869/869`), `Listener`, `watcher_gender_sensitive`, `ActorDirection` & `Comments`, `Conditionals`, `HOSTILITY_FLIP`, và `linked_conversations` (`49` chuỗi đa tệp, `0` tách mạch).
3. **Checklist 8 điểm bắt buộc trước khi đánh dấu `[done]`:**
   - [ ] **0 cụm dịch máy bị cấm** (`chết tiệt`, `quái gì`, `cái quái`, `vị/viên` trước chức danh thế tục/hải quân/quân sự).
   - [ ] **0 từ Hán-Việt nặng/kiếm hiệp** (`thiên hạ`, `nhân thế`, `trần thế`, `phàm trần`, `vạn vật`, `thống khổ`, `đại họa`, `hào hoa`, `khổ ải`, `kiếp nạn`).
   - [ ] **0 ngoặc đơn tiếng Anh `(Term)` trong `Bản 100`** và **0 rò từ phổ thông tiếng Anh trong `Bản 50`**.
   - [ ] **Khớp 100% với `THU_VIEN_THUAT_NGU.json`** (1.213 canon PoE 1 + toàn bộ thuật ngữ Deadfire + `0` trùng lặp trong 435 AutoLink Glossary ở cả 2 bản).
   - [ ] **Đủ và chuẩn `<FemaleText>`** cho mọi câu phân giới tính Watcher (kể cả `chatter/`), không làm hỏng giới tính NPC thứ 3, đổi xưng hô đúng tại cờ `HOSTILITY_FLIP`.
   - [ ] **100% token & thẻ bảo toàn** (63 `{...}`, 44 `[...]`, 27 `<...>`, dịch hover-gloss `neutralvalue://` đúng chuẩn, giữ đủ 7 dòng `\n` của Black Jacket `gui:5250` & `abilities:5168`).
   - [ ] **UTF-8 NFC**, đặt dấu thanh mới (`hóa`, `thủy`, `tòa`, `khóa`), ngoặc kép `"..."`, dấu câu ngoài nháy đơn (`'.` / `',`), nhịp thoại ~`1,05–1,13×` EN, không tự kiểm duyệt giọng hải tặc/thô tục.
   - [ ] Qua sạch **`validate_shard.py --strict-warnings`** (`0` lỗi, `0` cảnh báo) và **`qa_pronoun_continuity.py --edition all4 --fail-on-shifts`** (`0` cú nhảy xưng hô vô cớ).
