# Việt Hóa Pillars of Eternity II: Deadfire (`v5.1.0.266319`)

<p align="center">
  <img src="Hướng%20dẫn/Media/PoE2_VietHoa_Banner.png" alt="Việt Hóa Pillars of Eternity II: Deadfire (VNT93)" width="100%">
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Phi%C3%AAn%20b%E1%BA%A3n-v5.1.0.266319.4-2ea44f?style=flat-square" alt="Phiên bản: v5.1.0.266319.4">
  <img src="https://img.shields.io/badge/T%C6%B0%C6%A1ng%20th%C3%ADch-v5.1.0.266319%20%2B%203%20DLC%20%2B%20TBM-0969da?style=flat-square" alt="Tương thích: v5.1.0.266319 + 3 DLC + TBM">
  <img src="https://img.shields.io/badge/%C4%90%E1%BB%99%20ph%E1%BB%A7-100%25%20%2892.228%20m%E1%BB%A5c%29-8250df?style=flat-square" alt="Độ phủ: 100% (92.228 mục)">
  <img src="https://img.shields.io/badge/An%20to%C3%A0n-0%20.exe%20%E2%80%A2%20Kh%C3%B4ng%20s%E1%BB%ADa%20t%E1%BB%87p%20g%E1%BB%91c-1f883d?style=flat-square" alt="An toàn: 0 .exe • Không sửa tệp gốc">
  <img src="https://img.shields.io/badge/Ph%C3%A1t%20h%C3%A0nh-Mi%E1%BB%85n%20ph%C3%AD%20%E2%80%A2%20VNT93-d97706?style=flat-square" alt="Phát hành: Miễn phí • VNT93">
</p>

> [!IMPORTANT]
> **Dịch bởi AI — Hiệu chỉnh bởi VNT93.**  
> **Bản dịch này hoàn toàn miễn phí. Nếu bạn phải trả tiền để mua bản dịch này, bạn đã bị lừa.**

---

## 📊 Tổng quan nhanh

| Hạng mục | Thông tin |
| :--- | :--- |
| **Tựa game & DLC hỗ trợ** | ***Pillars of Eternity II: Deadfire*** `v5.1.0.266319` — **Base Game** + **3 DLC lớn** (*Beast of Winter*, *Seeker, Slayer, Survivor*, *The Forgotten Sanctum*) + **9 gói phụ** + **Đánh Theo Lượt (*Turn-Based Mode*)** + **Credits** + **Bảng DLC & Tin tức Menu chính** |
| **Độ phủ bản dịch** | **`92.228 / 92.228` mục (`100,00%`)** — `91.708` `.stringtable` + `461` tiêu đề *Credits* + `59` mục DLC/Tin tức |
| **Chế độ & Xưng hô** | **`TIẾNG VIỆT 100`** • **`TIẾNG VIỆT 50`** • **`ENGLISH`** • **`8.501` cặp Nam/Nữ Watcher** (bảo toàn 100% lồng tiếng Anh) |
| **Phông chữ Tiếng Việt** | **`Espinosa Nova (Việt hóa)`** *(10 mặt phông TMP SDF 2048×2048 giữ đủ shader gốc & chữ hoa 2 màu `CapitularIV`)* & **`Be Vietnam Pro`** + kéo cỡ chữ `0.70x–1.30x` |
| **Kiểm định 7/7 cổng QA** | `0` lỗi / `0` cảnh báo • `435/435` mục Glossary AutoLink không trùng • `0` cú nhảy xưng hô trên `154.379` cạnh hội thoại (cả 4 chế độ) |
| **Cơ chế cài đặt** | UnityDoorstop v4.5.0 + Lib.Harmony • **0 tệp `.exe`** • 100% Offline • Tương thích song song thư mục `override/` • Không sửa tệp game gốc |

---

## ✨ Tính năng nổi bật

- **3 chế độ ngôn ngữ chuyển đổi tức thì ngay trong lúc chơi:**
  - **`TIẾNG VIỆT 100` (Mặc định):** Việt hóa trọn vẹn cốt truyện, hội thoại, Lớp/Phân lớp/Đa lớp, Kỹ năng, Trang bị, Tàu thuyền, Địa danh, Phe phái và Bách khoa Eora sang tiếng Việt hiện đại sắc gọn.
  - **`TIẾNG VIỆT 50`:** Việt hóa tự nhiên cốt truyện & hội thoại; giữ nguyên tên Lớp, Phân lớp, 55 Đa lớp (*Multiclass*), Kỹ năng, Trạng thái, Trang bị, Địa danh, Phe phái và cơ chế Deadfire (*Empower, Power Level, Penetration, Armor Rating*, Hải chiến, Đánh Theo Lượt) bằng tiếng Anh (`25.497` mục phân tách riêng).
  - **`ENGLISH`:** Nguyên bản tiếng Anh gốc (nhấn **`F9`** để đối chiếu 2 chiều ngay lập tức).
- **Bảo toàn 100% lồng tiếng Anh & Vá lỗi xưng hô/vật phẩm của game gốc:** Giữ nguyên ngôn ngữ nền `english`, vá trực tiếp lỗi game gốc truyền nhầm giới tính NPC trong `Game.Chatter::GetNodeText` và vá dứt điểm lỗi `MouseInput` gây mất vật phẩm khi kéo tráo ô / tách chồng đồ.
- **2 bộ phông TextMeshPro SDF 2048×2048 giữ nguyên mọi hiệu ứng gốc:** Bảo toàn toàn bộ shader (`World-Map-Water`, `GLOW_ON`, `Metal BEVEL_ON`, `ShipName`, `DropShadow`, `Outline`) và căn khớp tuyệt đối chữ mở đầu **Drop-Cap `CapitularIV`** cho cả 2 bộ phông.
- **Tối ưu hiệu năng cho ổ cứng HDD/USB & máy 8 GB RAM (`v1.0.7`):** Giải nén song song đa luồng, đọc trước bộ phông ngay tại màn hình logo *companyintro*, ngủ đông IMGUI khi đóng menu và giải phóng ~45–90 MB RAM đệm ngay sau khi đẩy lên GPU.

---

## 📥 Hướng dẫn cài đặt

### Cách 1: PC Windows (Steam / GOG / Epic Games)
1. Mở thư mục cài đặt gốc của ***Pillars of Eternity II: Deadfire*** (nơi có tệp **`PillarsOfEternityII.exe`** và thư mục **`PillarsOfEternityII_Data/`**).
2. Mở **`Thư mục Việt Hóa/`**, chọn **toàn bộ các tệp và thư mục bên trong** (`winhttp.dll`, `doorstop_config.ini`, `LICENSE`, `THIRD_PARTY_NOTICES.txt`, `PoE2VietHoa/`) rồi **chép thẳng** vào cạnh **`PillarsOfEternityII.exe`** *(chọn **Replace / Chép đè** nếu đang cập nhật)*.
3. Khởi động **`PillarsOfEternityII.exe`** và trải nghiệm! Ở lần vào Menu chính đầu tiên, cửa sổ chọn nhanh sẽ hiện **1 lần duy nhất** để bạn chọn chế độ & phông chữ rồi bấm **`Áp dụng & Lưu`**.

### Cách 2: Steam Deck / Linux (qua Proton)
1. Chuyển sang **Desktop Mode**, chép toàn bộ nội dung trong **`Thư mục Việt Hóa/`** vào cạnh tệp **`PillarsOfEternityII.exe`**.
2. **Bước bắt buộc:** Mở **Steam → Properties của Pillars of Eternity II: Deadfire → General → Launch Options** và dán chính xác dòng:
   ```text
   WINEDLLOVERRIDES="winhttp=n,b" %command%
   ```
3. Quay lại **Gaming Mode** và vào game như bình thường.

---

## ⌨️ Phím tắt & Tùy chỉnh trong game

| Phím tắt | Chức năng |
| :--- | :--- |
| **`Ctrl + F10`** | Mở / Đóng **Bảng Tùy chọn Việt hóa** (tự tạm dừng trận đấu & chặn bấm xuyên): đổi nóng `TIẾNG VIỆT 100` / `TIẾNG VIỆT 50` / `ENGLISH`, chuyển nóng `Espinosa Nova (Việt hóa)` ↔ `Be Vietnam Pro`, kéo thanh **Tỷ lệ cỡ chữ (`0.70x – 1.30x`)**, bật/tắt thông báo VNT93 ở Menu chính và bấm **Lưu cấu hình**. |
| **`F9`** | Chuyển đổi nhanh 2 chiều giữa **bản Tiếng Việt đang dùng ↔ `ENGLISH`**. |
| **`F11`** | Tải lại nóng tệp `PoE2VietHoa/poe2_viethoa.pvh` và `config.ini` mà không cần thoát game. |
| **`ESC`** | Đóng nhanh bảng tùy chọn hoặc cửa sổ chọn lần đầu. |

- Tệp cấu hình: `PoE2VietHoa/config.ini` • Nhật ký chẩn đoán: `PoE2VietHoa/poe2_viethoa.log`.

---

## 📁 Cấu trúc thư mục

```text
9 Pillars of Eternity 2/
├── README.md                                          # Tài liệu hướng dẫn cài đặt & sử dụng
├── .gitignore                                         # Cấu hình loại trừ nhật ký & tệp tạm
├── Thư mục Việt Hóa/                                  # Chép toàn bộ nội dung vào thư mục chứa PillarsOfEternityII.exe
│   ├── winhttp.dll & doorstop_config.ini              # Trình nạp UnityDoorstop v4.5.0 (x64, 0 .exe)
│   ├── LICENSE & THIRD_PARTY_NOTICES.txt              # Giấy phép mã nguồn mở đầy đủ
│   └── PoE2VietHoa/
│       ├── PoE2VietHoa.dll & 0Harmony.dll             # Thư viện Việt hóa & Lib.Harmony 2.3.3.0
│       ├── poe2_viethoa.pvh                           # Gói dữ liệu hợp nhất 92.228 mục (~4,06 MB)
│       ├── config.ini                                 # Cấu hình chế độ, phông chữ, cỡ chữ & phím tắt
│       └── fonts/                                     # 20 mặt phông TMP SDF (EspinosaNova_VH & BeVietnamPro)
└── Hướng dẫn/
    ├── Media/
    │   └── PoE2_VietHoa_Banner.png                    # Ảnh giới thiệu tối giản (1300×372) cho GitHub
    ├── TRA_CUU_THUAT_NGU_PILLARS_OF_ETERNITY_2.xlsx   # Bảng Excel 8 tab liên kết đối chiếu EN | Bản 50 | Bản 100
    ├── THU_VIEN_THUAT_NGU.json                        # Từ điển chuẩn hóa 2.406 thuật ngữ (khóa cứng 1.213 canon PoE 1)
    ├── HUONG_DAN_DICH_THUAT.md                        # Quy chuẩn văn phong, ma trận xưng hô & token
    └── Ma_Nguon_CSharp/                               # Mã nguồn mở C# đầy đủ kèm hướng dẫn biên dịch (BUILD.md)
```

---

## 🗑️ Gỡ cài đặt (Trở về nguyên bản 100%)

Vào thư mục chứa `PillarsOfEternityII.exe` và xóa:
- Thư mục `PoE2VietHoa/`
- Các tệp `winhttp.dll`, `doorstop_config.ini`, `LICENSE`, `THIRD_PARTY_NOTICES.txt`
- *(Nếu dùng Steam Deck)*: Xóa dòng `WINEDLLOVERRIDES="winhttp=n,b" %command%` trong *Launch Options*.

---

## 📜 Lịch sử cập nhật (`v1.0.1` → `v5.1.0.266319.4 / v1.1.0`)

<details open>
<summary>Bấm để xem chi tiết các bản cập nhật kỹ thuật và sửa lỗi (v1.0.1 – v5.1.0.266319.4 / v1.1.0)</summary>

- **`v5.1.0.266319.4 / v1.1.0` (29/12/2026) — Kiểm toán xưng hô 16 lăng kính toàn bộ `92.228` mục (nối dữ liệu hệ thống game + đối chiếu `DE/RU/ZH/FR`):**
  - Vá **`313` mục** trên **`88` shard** sau 64 phiên thẩm định độc lập `O(1)` (`0` lỗi / `0` cảnh báo kỹ thuật, `0` cú nhảy xưng hô trên `154.379` cạnh hội thoại ở cả 4 chế độ):
    - **`227` mục `L1` + `5` mục thoại chiến đấu `L8`:** Xóa xung đột đại từ ngôi 1 / ngôi 2 nội dòng (`tôi / chúng tôi + ngươi / mày`, `ta + ngài / ông / bà / anh / cô`) để giữ nhất quán 100% mạch cảm xúc từng nhân vật.
    - **`34` mục `L3`:** Tách rạch ròi `chúng ta` (gộp người nghe) thành `bọn ta / chúng tôi` khi ngữ cảnh loại trừ người nghe.
    - **`23` mục `L16a`:** Chuẩn hóa ngôi thứ 2 số nhiều khi nói với cả nhóm/tập thể theo đồng thuận `DE + ZH`.
    - **`12` mục `L15`:** Đồng bộ thứ bậc anh/chị/em theo canon Eora (`Nera` & `Larro Bardatto`, cùng chuỗi nhật ký nhiệm vụ *The Last Pilgrimage* trong DLC *Beast of Winter*).
    - **`9` mục `L9 / L11` + `3` mục `L2 / L4 / L6`:** Chuẩn hóa giới tính ngôi 2 trong thoại NPC ↔ NPC, sửa rò rỉ 4 ô đại từ / UI / dòng lạc giọng và thu gọn các nhánh `FemaleText` thừa trong cảnh chỉ có NPC (**`8.501`** cặp Nam/Nữ Watcher chính xác).
- **`v5.1.0.266319.3 / v1.0.9` (25/12/2026) — Hậu kiểm đồng âm UI đa ngôn ngữ & lọc xưng hô/số nhiều/giới tính qua gói tiếng Nga chính thức (`Vai A ➔ Tường lửa 0-Cyrillic ➔ Vai B`):**
  - **Đồng âm UI (đối chiếu `EN + RU + ZH + DE + FR` + xác minh IL `Assembly-CSharp.dll`):** Sửa `game/gui:4648` (`"Turn"` trong bảng thời lượng thao tác tàu `UIShipActionDurationGetter`) từ `"Lượt"` thành **`"Quay tàu"`** (`Bản 100`; giữ `"Turn"` ở `Bản 50`).
  - **Lọc xưng hô & ngữ dụng hội thoại (`925` ứng viên ➔ `42` phiếu qua tường lửa `0`-Cyrillic ➔ `42` bản sửa tinh chỉnh mù trên `29` shard):**
    - **`39` câu số nhiều ngôi thứ 2** (tách rõ nhóm/thủy thủ đoàn/phe phái/các tộc người `Kith` bằng `các ngươi / các người / mấy người / hai người / bên cô / bên bà / bọn mày / mọi người` khi nói về tập thể thay vì số ít).
    - **`2` câu bổ sung biến thể Nữ Watcher (`FemaleText`)** còn sót ở `The Rotted Lady` (`gã` → `ả`) và `Serafen` (`cậu` → `cô`), đồng thời thu gọn `6` bản Nữ dư thừa khi chuyển sang ngôi 2 số nhiều (`8.508` cặp Nam/Nữ chính xác).
    - **`1` câu sửa sai giới tính NPC ẩn** ở `lax03_00_cv_archmage_critpath:79` (Người Nhìn Hồn gọi Đại Pháp sư nữ Llengrath `Anh` → **`Bà`**).
- **`v1.0.8` — Dịch mới toàn bộ 61 shard sau mốc nén ngữ cảnh 512K theo kiến trúc `O(1)` & chuẩn hóa văn phong toàn game:**
  - Dịch mới hoàn toàn từ bản Anh gốc (ẩn bản cũ) toàn bộ `61` shard (`18.244` mục) được viết sau mốc nén ngữ cảnh `512K` cùng `59` chuỗi DLC & Tin tức Menu chính qua `645` phiên độc lập `O(1)` (`1 micro-batch = 1 phiên mới tinh`, đỉnh tối đa `27.382` token trên `Gemini 4 Neon XHigh`, nâng tổng cặp xưng hô Nam/Nữ Watcher từ `8.349` lên **`8.512`**).
  - Rà soát & chuẩn hóa sạch **`352` mục** trên `125` shard còn lại theo chuẩn văn phong hiện đại mới (`0 / 92.228` lỗi Hán-Việt cổ, calque dịch máy và `viên` hành chính), giữ nguyên khóa cứng `435/435` mục Glossary AutoLink, `505` câu mẫu chuẩn và bộ biểu ngữ Đánh Theo Lượt `v1.0.3`.
- **`v1.0.7` — Tối ưu chuyên sâu ổ cứng HDD/USB & máy 8 GB RAM:**
  - Giải nén song song `poe2_viethoa.pvh` trên luồng nền song song với `Harmony.PatchAll()`.
  - Đọc trước 10 mặt phông `.tmpsdf` ở mức `BelowNormal` ngay tại màn hình logo `companyintro`, triệt tiêu khựng `1,5–3,0 giây` do ổ HDD/USB ngủ đông.
  - Bỏ 100% lệnh quét `Resources.FindObjectsOfTypeAll` sau khi nạp cảnh; tích hợp co giãn `FontScale` O(1) lúc `Awake()`.
  - Giải phóng `~45–90 MB` mảng đệm sau khi tải texture SDF lên VRAM GPU (`makeNoLongerReadable=true`) và giữ luồng `StreamWriter` cố định cho tệp log.
- **`v1.0.6` — Sửa lỗi mất vật phẩm khi kéo tráo ô / tách chồng đồ & kẹt hover World Map:** Khắc phục xung đột khởi tạo tĩnh `GripDigital.Poe2.MouseInput..cctor()` của game gốc `v5.1.0.266319` qua 8 bản vá an toàn `VirtualMouse.Instance`.
- **`v1.0.5` — Chống treo `Not Responding` lúc tải cảnh `MasterUI` trên HDD:** Dời lượt quét bù sang `Update()`, bỏ Reflection `UnwrapPanelMaterial` trên 99%+ nhãn TMP và chuyển cache sang `ConcurrentDictionary`.
- **`v1.0.4` — Triệt tiêu tụt FPS khi lái tàu trên World Map:** Bỏ vòng quét định kỳ mỗi 2 giây, ngủ đông hoàn toàn `OnGUI` khi đóng bảng `Ctrl + F10` và tối ưu không khóa đường nóng tra chuỗi.
- **`v1.0.3` — Sửa lệch lớp nét đỏ chữ hoa 2 màu `CapitularIV` & chuẩn hóa biểu ngữ Theo lượt / Hải chiến:** Khóa khớp `0,00 px` `LowerLabel`/`LowerLabel2` và đảo chuẩn ngữ pháp tiếng Việt (`Thứ tự lượt: 3`, `Tỷ lệ 75%`, `Lượt thứ 3 của bạn`).
- **`v1.0.2` — Chặn bấm chuột xuyên bảng `Ctrl + F10`, tự tạm dừng chiến đấu & chống văng `SceneCulling`:** Đưa mọi thao tác đổi phông / chế độ vào hàng đợi `Update()`.
- **`v1.0.1` — Việt hóa trọn khung DLC Miễn phí & 23 bài Tin tức Menu chính + căn thẳng chữ mở đầu `CapitularIV` trên `Be Vietnam Pro`.**

</details>

---

## ⚖️ Bản quyền Mã nguồn mở & Ghi công

- **Bản dịch Tiếng Việt & Mod `PoE2VietHoa` (`MIT License`):** Dịch bởi **AI** — Hiệu chỉnh bởi **VNT93** (100% miễn phí; mã nguồn mở tại `Hướng dẫn/Ma_Nguon_CSharp/`).
- **UnityDoorstop v4.5.0 (`CC0 / MIT`):** Tệp `winhttp.dll` từ **NeighTools/UnityDoorstop** (`https://github.com/NeighTools/UnityDoorstop`).
- **Lib.Harmony v2.3.3.0 (`MIT License`):** Thư viện `0Harmony.dll` của **Andreas Pardeike** (`https://github.com/pardeike/Harmony`).
- **Be Vietnam Pro & Berkshire Swash (`SIL Open Font License 1.1`):** Kèm nguyên vẹn tệp `OFL.txt` trong thư mục `fonts/`.
- **Espinosa Nova & RotundaBoldAlt (Việt hóa):** Phiên bản SDF bổ sung dấu tiếng Việt phục vụ phi thương mại cho bản Việt hóa miễn phí *Pillars of Eternity II: Deadfire*.
