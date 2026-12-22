# Việt Hóa Pillars of Eternity II: Deadfire `v5.1.0.266319` (Hợp Nhất Bản 100% • Bản 50% • English)

> **Dịch bởi AI — Hiệu chỉnh bởi VNT93.**  
> **Bản dịch này là miễn phí, nếu bạn trả tiền cho bản dịch này, bạn đã bị lừa.**

> [!NOTE]
> **Bản phát hành hoàn chỉnh `v1.0.7` — Phủ trọn `92.228 / 92.228` mục (`100,00%`):**
> Bao gồm toàn bộ **Base Game** + **3 DLC lớn** (*Beast of Winter*, *Seeker, Slayer, Survivor*, *The Forgotten Sanctum*) + **9 gói nội dung phụ & Chế độ Đánh Theo Lượt (*Turn-Based Mode*)** + **`461` tiêu đề vai trò `Credits`** + **`59` chuỗi ngoài `.stringtable`** (khung **DLC Miễn phí / DLC Mở rộng** `AvailablePackage` và **Bảng Tin tức Menu chính** `NewsArchive`), tích hợp **`8.349` cặp xưng hô Nam/Nữ Watcher** (gấp `16,5×` so với `504` dòng gốc), **`25.922` mục phân tách Bản 50 / Bản 100**, và đã vượt qua toàn bộ **7 cổng kiểm định QA tự động** (`0` lỗi, `0` cảnh báo, `0` trùng trên `435/435` mục Glossary AutoLink, `0` cú nhảy xưng hô vô cớ trên `154.379` cạnh hội thoại ở cả 4 chế độ).
>
> **Cập nhật `v1.0.7`:**
> - **Tối ưu chuyên sâu cho ổ cứng cơ HDD / ổ cứng gắn ngoài USB & máy 8 GB RAM (giảm trắng màn hình lúc khởi động, triệt tiêu khựng đơ khi vào game / mở sách / chiến đấu):**
>   1. **Giải nén song song `poe2_viethoa.pvh` phía sau `Harmony.PatchAll()`:** Đọc tuần tự `4,24 MB` một lượt duy nhất (0 tranh chấp đầu đọc HDD), sau đó đẩy toàn bộ `~330–385 ms` giải nén GZip + kiểm tra CRC32 + dựng từ điển `91.767` mục sang luồng nền chạy song song trên nhân CPU thứ 2 trong lúc luồng chính cài đặt Harmony.
>   2. **Đọc trước (Background Prefetch) 10 mặt phông `.tmpsdf` trong màn hình chờ logo `companyintro`:** Tận dụng khoảng nghỉ `~10,9 giây` ở màn hình logo Obsidian (lúc game gốc 0 đọc đĩa) để đọc tuần tự và giải nén sẵn bộ phông đang dùng ở mức ưu tiên `BelowNormal` (`~0,35 giây`), giúp quá trình nạp `MainMenu` / `MasterUI` không còn bị giằng đầu đọc HDD và **triệt tiêu hoàn toàn cú đơ `1,5–3,0 giây` do ổ cứng HDD/USB ngủ đông phải quay đĩa lại** khi lần đầu mở sách, hộp thoại tương tác hoặc giao diện mới giữa trận.
>   3. **Loại bỏ 100% lệnh quét `Resources.FindObjectsOfTypeAll` sau khi nạp cảnh:** Tích hợp thẳng co giãn `FontScale` của các nhãn TMP độc lập vào `Patch_TextMeshPro_LoadFontAsset` / `Patch_TextMeshProUGUI_LoadFontAsset` (`O(1)` ngay lúc `Awake()`), xóa bỏ hoàn toàn cú khựng quét `76.000–116.000+` đối tượng Unity sau khi vừa vào bản đồ mới; đồng thời trì hoãn nạp `fonts.bundle` của bảng `Ctrl+F10` tới đúng lần đầu hiển thị.
>   4. **Giải phóng `~45–90 MB` RAM chết & cắt bỏ `~60 MB` bộ đệm LOH nhân đôi trên máy 8 GB RAM:** Giải nén GZip trực tiếp vào mảng đích kích thước chuẩn (bỏ `MemoryStream.ToArray()` nhân đôi trên Large Object Heap) và giải phóng ngay mảng đệm `AtlasRaw` (`4,19 MB`/mặt phông) + bảng `Glyphs`/`KerningPairs` ngay sau khi đẩy texture SDF lên VRAM GPU (`makeNoLongerReadable=true`), chống tràn sang `pagefile.sys` trên ổ HDD.
>   5. **Giữ luồng ghi `poe2_viethoa.log` cố định (`StreamWriter`):** Thay thế `File.AppendAllText` đóng/mở tệp trên từng dòng log (vốn kích hoạt vòng lặp `CreateFileW`/`CloseHandle` và quét tệp của trình diệt virus trên ổ USB/HDD).
>
> **Cập nhật `v1.0.6`:**
> - **Sửa dứt điểm lỗi mất vật phẩm khi kéo đè tráo đồ / tách chồng đồ & lỗi kẹt hover trên World Map (`GripDigital.Poe2.MouseInput` `NullReferenceException`):** Khắc phục triệt để xung đột thứ tự khởi tạo tĩnh `MouseInput..cctor()` của bản game gốc `v5.1.0.266319` (vốn đọc `VirtualMouse.Instance` một lần duy nhất vào trường `readonly Mouse` trước khi `GameInput.OnyxAwake()` kịp tạo `VirtualMouse`, dẫn đến `MoveOffScreen()` ném `NullReferenceException` giữa chừng `UIInventoryGridItem.TryDropItemFinal` làm mất vật phẩm đang kéo tráo ô, hỏng tách chồng đồ `SplitStack` và cắt ngang `WorldMapNPC.StopHover` / `WorldMapUsable.StopHover`). Đã kiểm toán toàn bộ `43/43` lớp mục tiêu Harmony và bổ sung 8 bản vá an toàn `VirtualMouse.Instance` trực tiếp.
>
> **Cập nhật `v1.0.5`:**
> - **Loại bỏ hoàn toàn độ trễ đồng bộ lúc nạp cảnh `MasterUI` / chuyển bản đồ (chống treo `AppHangB1` `Not Responding` trên HDD/ổ cứng gắn ngoài USB):**
>   1. **Bỏ chạy `ApplyActiveFontLive()` đồng bộ trong `SceneManager.sceneLoaded`:** Nhường việc nạp phông tức thì cho `Patch_UIDynamicFontManager_GetBaseFont` + `Patch_TextMeshPro_LoadFontAsset` lúc `Awake()`, còn lượt quét bù nhãn độc lập & căn `UICapitularLabel` chạy 1 lần trong `Update()` sau khi Windows đã bơm xong hàng đợi thông điệp (không còn quét/dựng lưới TMP lặp lại 2–3 lần liên tiếp ngay giữa màn hình chờ).
>   2. **Bỏ Reflection `UnwrapPanelMaterial` trên 99%+ nhãn TMP:** Chỉ gọi `TMP_Text.ParentPanel` khi tên material thực sự chứa hậu tố `" (UIPanel)"`, loại bỏ hàng nghìn lượt leo cây Transform trong lúc tải `MasterUI` (`1.877` nhãn TMP).
>   3. **Chuyển cache `TranslationStore` sang `ConcurrentDictionary`:** Giữ nguyên đọc không khóa (`~37 ns/lần gọi`) và xóa sạch chi phí sao chép `O(N²)` khi nạp bảng chuỗi mới.
>
> **Cập nhật `v1.0.4`:**
> - **Khắc phục triệt để lỗi tụt FPS / khựng khung hình khi lái tàu trên World Map (`PoE2VietHoa.dll` `v1.0.4`):**
>   1. **Loại bỏ vòng quét định kỳ mỗi 2 giây (`Resources.FindObjectsOfTypeAll`):** Thay bộ quét vô hạn chạy xuyên suốt gameplay (vốn phải duyệt `116.000+` đối tượng scene và gọi `2.056+` Reflection/GC boxing trên `masterui` + `freeworldmap`) bằng duy nhất 1 lượt quét bù một lần (`0,75s`) ngay sau khi nạp cảnh mới.
>   2. **Ngủ đông tuyệt đối Unity IMGUI (`OnGUI`) khi không mở menu:** Tách `OnGUI()` sang component `PoE2VietHoaGuiHost` tự tắt (`enabled = false`) trong lúc chơi, loại bỏ 100% chi phí `GUIManager::DoGUIEvent` phát sinh trên từng sự kiện di/kéo chuột lái tàu (`MouseMove`/`MouseDrag`).
>   3. **Tối ưu đường nóng 54 hook đầu vào & tạm dừng + bỏ khóa mutex `TranslationStore`:** Gom trạng thái Overlay thành cờ `bool` tĩnh `O(1)`, dời kiểm tra `IsTextInputFocused()` vào bên trong phím tắt `F9`/`F11`, thêm cờ tắt sớm `UIAnchor.Reposition()` (tránh P/Invoke trên `4.632` `UIAnchor`), và chuyển `TranslationStore.TryGetText` sang ảnh chụp `volatile` không khóa (`~41 ns/lần gọi`, 0 tranh chấp lock).
>
> **Cập nhật `v1.0.3`:**
> - **Sửa dứt điểm lỗi lệch lớp nét đỏ trong khung chữ hoa 2 màu (`Espinosa Nova` `CapitularIV`):** Vô hiệu hóa component `.UIAnchor` thừa gắn riêng trên lớp chữ đỏ `Capitular2` của hộp thoại tương tác kể chuyện (`ScriptedInteraction`, vốn tự bắt dính theo hộp biên chữ rồi tự hủy sau 1 khung hình nên gây lệch `+7,87 px` lên trên / `+1,5 px` sang phải khi chuyển `Be Vietnam Pro → Espinosa Nova` hoặc khi chữ đầu có dấu cao tiếng Việt như `Á`/`Ắ`/`Ế`/`Ố`), đồng thời khóa chặt tọa độ `(x, y)` và cỡ chữ của `LowerLabel`/`LowerLabel2` khớp tuyệt đối `0,00 px` với khung chữ `CapitalLabel` trên cả 7 prefab chữ hoa của Deadfire.
> - **Chuẩn hóa trật tự câu tiếng Việt trên biểu ngữ Chiến đấu Theo lượt & Hải chiến (`poe2_viethoa.pvh` `v1.0.3`):** Đảo chuẩn ngữ pháp tiếng Việt cho biểu ngữ lượt đánh (`Edér • Thứ tự lượt: 3` ở Bản 100 / `Edér • Initiative: 3` ở Bản 50 thay vì `3 Thứ tự lượt`), tỷ lệ chạy thoát hải chiến (`Tỷ lệ 75%` thay vì `75% Tỷ lệ`) và tiêu đề lượt hải chiến (`Lượt thứ 3 của bạn` / `Lượt thứ 3 của kẻ địch`).
>
> **Cập nhật `v1.0.2`:**
> - **Chặn tuyệt đối bấm chuột xuyên bảng `Ctrl + F10` & Tự động tạm dừng chiến đấu:** Khóa toàn bộ input 3D/UI/Camera/Bản đồ thế giới (`GameInput`, `InGameUIManager`, `Player`, `WorldMapPlayer`, `CameraControl`, `UIWindowManager`, `UICamera`, `EventSystem`) khi bảng `Ctrl + F10` hoặc cửa sổ chọn lần đầu đang mở, kèm cơ chế chờ nhả nút chuột/ESC 2 khung hình và tự động tạm dừng chiến đấu (`Time.timeScale = 0` không làm kẹt trạng thái gốc) ở cả chế độ Thời gian thực lẫn Theo lượt.
> - **Sửa dứt điểm lỗi văng game (`SceneCulling`) khi đổi phông giữa chiến đấu:** Tách toàn bộ thao tác đổi phông / đổi chế độ / chỉnh cỡ chữ / tải lại `F11` khỏi pha `OnGUI()` sang hàng đợi chạy an toàn trong `Update()`, đồng thời kiểm tra chặt `CanSafelyForceMeshUpdate()` & dọn tham chiếu nhãn đã hủy khi chuyển cảnh.
>
> **Cập nhật `v1.0.1`:**
> - Việt hóa đầy đủ cả 2 bản (`Bản 50` & `Bản 100`) cho khung **DLC Miễn phí** (`Critical Role Pack`, `Rum Runner's Pack`, `Beard and Hair Pack`, `Scalawags Pack`, `The Deck of Many Things`), tooltip DLC thiếu ở mục Save, popup khuyến mãi DLC và toàn bộ **23 bài Tin tức Menu chính** (`NewsArchive.xml`), đổi nóng trực tiếp bằng `F9` / `Ctrl+F10`.
> - Căn thẳng tuyệt đối chữ cái lớn mở đầu (**Drop-Cap `CapitularIV`**) trên bộ phông **Be Vietnam Pro** ngang mép trên dòng 1 và ngang đáy dòng 3 (cân chỉnh `Ascender = 90.0`, `CapHeight = 73.26`, khoảng cách lề phải `+8,9 px`, gom gọn dấu chồng trên 56 chữ hoa có dấu tiếng Việt không chạm khung chỉ số phía trên, kèm tự động đồng bộ `AlignNonIlluminatedCapitular` khi đổi cỡ chữ hoặc đổi phông nóng).

---

## 1. Giới thiệu tổng quan

Bộ Việt hóa nạp trực tiếp trên **RAM** (không sửa đổi bất kỳ tệp nguyên bản nào của game) dành cho ***Pillars of Eternity II: Deadfire*** phiên bản **`v5.1.0.266319`** (`Unity 2019.4.41f1 x64 MonoBleedingEdge`), hướng tới phủ trọn **100%** trò chơi (Base Game + *Beast of Winter* + *Seeker, Slayer, Survivor* + *The Forgotten Sanctum* + 9 gói phụ + Chế độ Đánh Theo Lượt *Turn-Based Mode* + `Credits`).

### Điểm nổi bật của kiến trúc nạp RAM (Không sửa tệp gốc — Không dùng `.exe`)
- **An toàn tuyệt đối & 100% Offline:** Chạy bằng **UnityDoorstop v4.5.0** (`winhttp.dll` + `doorstop_config.ini`) kết hợp **Lib.Harmony 2.3.3.0** (`0Harmony.dll`). **Chứa 0 tệp `.exe`**, không kết nối mạng, tương thích song song với các mod thư mục `override/` và **không chỉnh sửa bất kỳ tệp gốc nào của game**.
- **3 chế độ ngôn ngữ trong một gói duy nhất** (đổi trực tiếp ngay giữa game không cần khởi động lại):
  - **`TIẾNG VIỆT 100` (Mặc định):** Việt hóa trọn vẹn cốt truyện, hội thoại, Lớp/Phân lớp/Đa lớp, Kỹ năng, Trang bị, Tàu thuyền, Địa danh, Phe phái và Bách khoa Eora sang tiếng Việt hiện đại sắc gọn, không rậm Hán-Việt.
  - **`TIẾNG VIỆT 50`:** Việt hóa tự nhiên cốt truyện & hội thoại; giữ nguyên tiếng Anh tên Lớp, Phân lớp, 55 Đa lớp (*Multiclass*), Kỹ năng, Trạng thái (*Affliction/Inspiration*), Trang bị, Địa danh, Phe phái, cơ chế Deadfire (*Empower, Power Level, Penetration, Armor Rating*, Hải chiến, Đánh Theo Lượt) để tiện tra Wiki / xây dựng nhân vật (*build*).
  - **`ENGLISH`:** Nguyên bản tiếng Anh gốc (nhấn **`F9`** bất kỳ lúc nào để lật đối chiếu 2 chiều Việt ↔ Anh).
- **Bảo toàn 100% lồng tiếng Anh & Vá lỗi xưng hô Nam/Nữ Watcher:** Giữ nguyên ngôn ngữ nền `english`, không chạm `FemaleVersionExists` nên 100% lồng tiếng Anh luôn phát đủ cho cả Watcher Nam lẫn Nữ; đồng thời vá trực tiếp lỗi game gốc truyền nhầm giới tính NPC nói trong `Game.Chatter::GetNodeText` giúp thoại nền `chatter/` xưng hô đúng giới tính Người Nhìn Hồn.
- **2 bộ phông TextMeshPro SDF 2048×2048 nướng sẵn (`P2SF v1`) bảo toàn mọi shader gốc:**
  - **`Espinosa Nova (Việt hóa)` (Mặc định):** Vá đủ **`134/134` ký tự tiếng Việt chuẩn UTF-8 NFC** cho cả 10 mặt phông gốc (`EspinosaNova` 6 mặt + `Logo` + `RotundaBoldAlt` thư pháp + `BerkshireSwash` tên tàu + `ARIAL`), giữ nguyên mọi shader gốc (`World-Map-Water`, `GLOW_ON`, `Metal BEVEL_ON`, `ShipName`, `DropShadow`, `Outline`, `Credits`), chữ mở đầu 2 màu **`CapitularIV`**, và loại bỏ 5 chữ ghép Baroque tùy chọn (`ch/ct/sp/ft/st`) để tiếng Việt đọc sắc nét.
  - **`Be Vietnam Pro` (`SIL OFL 1.1`):** Bộ phông không chân thiết kế riêng cho tiếng Việt, nướng sẵn atlas SDF 2048×2048 đã cân chỉnh tỷ lệ quang học khớp hộp thoại Deadfire, đi kèm gói `fonts.bundle` động Unity 2019.4 cho bảng `OverlayUI` + thanh chỉnh cỡ chữ (`0.70x – 1.30x`) trong `Ctrl + F10`.

---

## 2. Cấu trúc thư mục phát hành

- 📄 **`README.md`**: Tài liệu hướng dẫn cài đặt, phím tắt, kiểm chứng và bản quyền.
- 📁 **`Thư mục Việt Hóa/`**: Trọn bộ tệp cài đặt sẵn sàng chép thẳng vào thư mục gốc của game (**0 tệp `.exe`**):
  - `winhttp.dll` & `doorstop_config.ini` — Trình nạp **UnityDoorstop v4.5.0** (x64).
  - `LICENSE` & `THIRD_PARTY_NOTICES.txt` — Giấy phép mã nguồn mở đầy đủ.
  - `PoE2VietHoa/PoE2VietHoa.dll` & `PoE2VietHoa/0Harmony.dll` — Mod nạp RAM & thư viện Harmony.
  - `PoE2VietHoa/poe2_viethoa.pvh` — Gói từ điển nhị phân `PVH2` (GZip + CRC32, cả `VI100` & `VI50`, Nam/Nữ + `Credits`).
  - `PoE2VietHoa/config.ini` — Cấu hình chế độ, phông chữ, tỷ lệ cỡ chữ và phím tắt.
  - `PoE2VietHoa/fonts/EspinosaNova_VH/` & `PoE2VietHoa/fonts/BeVietnamPro/` — Hai bộ phông TMP SDF (`*.tmpsdf` + `font_manifest.json` + `BeVietnamPro/fonts.bundle` cho OverlayUI).
- 📁 **`Tai_Lieu_Tra_Cuu/`**: Tài liệu tham khảo mở cho cộng đồng:
  - `TRA_CUU_THUAT_NGU_PILLARS_OF_ETERNITY_2.xlsx` — Bảng Excel 8 trang liên kết đối chiếu `EN | Bản 50 | Bản 100`.
  - `THU_VIEN_THUAT_NGU.json` — Thư viện thuật ngữ chuẩn hóa dạng JSON (`2.406` mục, khóa cứng `1.213` canon PoE 1).
  - `HUONG_DAN_DICH_THUAT.md` — Quy chuẩn văn phong, chống rậm Hán-Việt, ma trận xưng hô & token.
  - `Ma_Nguon_CSharp/` — Toàn bộ mã nguồn mở C# của `PoE2VietHoa.dll` kèm hướng dẫn biên dịch (`BUILD.md`).

---

## 3. Hướng dẫn cài đặt (3 bước — Không cần chạy `.exe`)

### Cách 1: Dành cho PC Windows (Steam / GOG / Epic Games)
1. Mở thư mục cài đặt gốc của ***Pillars of Eternity II: Deadfire*** (nơi có tệp **`PillarsOfEternityII.exe`** và thư mục **`PillarsOfEternityII_Data`**).
2. Mở thư mục **`Thư mục Việt Hóa/`**, chọn **toàn bộ các tệp và thư mục bên trong** (`winhttp.dll`, `doorstop_config.ini`, `LICENSE`, `THIRD_PARTY_NOTICES.txt`, và thư mục `PoE2VietHoa/`) rồi **chép thẳng** vào cạnh tệp **`PillarsOfEternityII.exe`** *(chọn **Replace / Chép đè** nếu đang cập nhật)*.
3. Khởi động **`PillarsOfEternityII.exe`** (hoặc bấm *Play* trên Steam / GOG / Epic) và trải nghiệm!
   - Ở lần đầu tiên vào tới Menu chính, cửa sổ chọn nhanh sẽ hiện lên **1 lần duy nhất** để bạn chọn **Chế độ (`TIẾNG VIỆT 100` / `TIẾNG VIỆT 50` / `ENGLISH`)** và **Phông chữ (`Espinosa Nova gốc Việt hóa` / `Be Vietnam Pro`)** rồi bấm **`Áp dụng & Lưu`**.

### Cách 2: Dành cho Steam Deck / Linux (qua Proton)
1. Chuyển sang **Desktop Mode** và mở thư mục cài đặt gốc của game (nơi có tệp **`PillarsOfEternityII.exe`**).
2. Chép toàn bộ nội dung bên trong **`Thư mục Việt Hóa/`** (`winhttp.dll`, `doorstop_config.ini`, `LICENSE`, `THIRD_PARTY_NOTICES.txt`, `PoE2VietHoa/`) vào cạnh tệp **`PillarsOfEternityII.exe`**.
3. **Bước bắt buộc:** Mở **Steam → Properties (Thuộc tính) của Pillars of Eternity II: Deadfire → General → Launch Options (Tùy chọn khởi chạy)** và dán chính xác dòng sau:
   ```
   WINEDLLOVERRIDES="winhttp=n,b" %command%
   ```
   *(Nếu thiếu dòng này, Proton sẽ dùng `winhttp.dll` mặc định của Wine và bỏ qua UnityDoorstop, khiến game vẫn hiển thị tiếng Anh gốc).*
4. Quay lại **Gaming Mode** và vào game như bình thường.

### Gỡ cài đặt (trả về nguyên bản 100%)
Bản mod **không chỉnh sửa bất kỳ tệp gốc nào của game**. Để gỡ sạch hoàn toàn, vào thư mục chứa `PillarsOfEternityII.exe` và xóa:
- Thư mục **`PoE2VietHoa/`**
- Các tệp **`winhttp.dll`**, **`doorstop_config.ini`**, **`LICENSE`**, **`THIRD_PARTY_NOTICES.txt`**
- *(Nếu dùng Steam Deck)*: Xóa dòng `WINEDLLOVERRIDES="winhttp=n,b" %command%` trong *Launch Options*.

---

## 4. Phím tắt & Tùy chỉnh trong game

| Phím tắt | Chức năng |
| :--- | :--- |
| **`Ctrl + F10`** | Mở / Đóng **Bảng Tùy chọn Việt hóa** ngay trong game: đổi nóng `TIẾNG VIỆT 100` / `TIẾNG VIỆT 50` / `ENGLISH`, chuyển nóng `Espinosa Nova (Việt hóa)` ↔ `Be Vietnam Pro`, kéo thanh **Tỷ lệ cỡ chữ (`0.70x – 1.30x`)**, bật/tắt thông báo VNT93 ở Menu chính và bấm **Lưu cấu hình**. |
| **`F9`** | Chuyển đổi nhanh 2 chiều giữa **bản Tiếng Việt đang dùng ↔ `ENGLISH`** để đối chiếu câu chữ gốc ngay lập tức. |
| **`F11`** | Tải lại nóng tệp `PoE2VietHoa/poe2_viethoa.pvh` và `config.ini` mà không cần thoát game. |
| **`ESC`** | Đóng nhanh bảng tùy chọn hoặc cửa sổ chọn lần đầu. |

- **Nhật ký chẩn đoán:** Mod tự ghi log trạng thái nạp phông/bản dịch tại `PoE2VietHoa/poe2_viethoa.log`.

---

## 5. Thông Số Kiểm Định Chất Lượng (`v1.0.7` — 7/7 Cổng QA Đạt `0` Lỗi)

| Hạng mục | Kết quả kiểm chứng |
| :--- | :--- |
| **Độ phủ toàn game** | **`92.228 / 92.228` (`100,00%`)** = `91.708` `.stringtable` (`63.844` hội thoại + `20.127` UI/kỹ năng/vật phẩm/bách khoa + `4.982` thoại nền chatter + `2.755` nhiệm vụ, phủ sạch `665/665` khóa chồng lấp DLC) + `461` tiêu đề `Credits` (`221` chuỗi duy nhất) + `59` chuỗi ngoài `.stringtable` (`16` DLC Miễn phí/Mở rộng + `43` bài Tin tức Menu chính). |
| **Song bản & Xưng hô Nam/Nữ** | **`25.922`** mục phân tách `Bản 50 / Bản 100`; **`8.349`** cặp xưng hô Nam/Nữ Watcher ở cả 2 bản; tỷ lệ độ dài hội thoại **`1,078×` (`vi100`) / `1,071×` (`vi50`)**. |
| **Kiểm toán liền mạch xưng hô (`all4`)** | **`154.379` cạnh hội thoại** (`65.816` cặp cùng vai, `2.903` cạnh xuyên tệp trên `49/49` chuỗi) — **`0` cú nhảy xưng hô vô cớ** trên cả 4 chế độ (`vi100_def`, `vi100_fem`, `vi50_def`, `vi50_fem`). |
| **Bách khoa AutoLink & Kỹ thuật** | **`435 / 435`** mục `Glossary` tự gắn link (**`0` trùng lặp** trên cả `vi100` & `vi50`); **`0`** lỗi token/tag/Unicode NFC/dấu thanh/cụm dịch máy; giữ nguyên cấu trúc 7 dòng Black Jacket (`gui#5250`, `abilities#5168`). |
| **Song phông TMP SDF & Harmony RAM** | **`20 / 20`** mặt phông TMP SDF (`134/134` dấu VN NFC, `0` chữ ghép Baroque biến dạng `'ch'`, căn chuẩn `67/67` chữ hoa Drop-Cap `BeVietnamPro` & khóa trùng khớp `0,00 px` 2 lớp chữ hoa `EspinosaNova_VH`) + `BeVietnamPro/fonts.bundle` (`UNCONSUMED=0`); **`83/83`** Harmony targets khớp tuyệt đối (`0` lệnh sửa lưới trong `OnGUI`); **`0`** tệp `.exe`; **`0`** tệp game gốc bị thay đổi. |

---

## 6. Bản quyền Mã nguồn mở & Ghi công (Credits / Attribution)

- **Bản dịch tiếng Việt & Mod RAM `PoE2VietHoa` (`MIT License`):** Dịch bởi **AI** — Hiệu chỉnh bởi **VNT93** (100% miễn phí). Toàn bộ mã nguồn C# mở nằm tại `Tai_Lieu_Tra_Cuu/Ma_Nguon_CSharp/`.
- **UnityDoorstop v4.5.0 (`CC0 1.0 Universal / MIT`):** Tệp `winhttp.dll` nguyên bản từ **NeighTools/UnityDoorstop** (`https://github.com/NeighTools/UnityDoorstop`).
- **Lib.Harmony v2.3.3.0 (`MIT License`):** Thư viện `PoE2VietHoa/0Harmony.dll` của **Andreas Pardeike** (`https://github.com/pardeike/Harmony`).
- **Be Vietnam Pro (`SIL Open Font License 1.1`):** Bộ phông chữ mã nguồn mở từ **Be Vietnam Pro Project Authors** (`https://github.com/bettergui/BeVietnamPro`, kèm `PoE2VietHoa/fonts/BeVietnamPro/OFL.txt`).
- **Berkshire Swash (`SIL Open Font License 1.1`):** Bộ phông chữ tên tàu từ **Astigmatic (AOETI)** (kèm `PoE2VietHoa/fonts/EspinosaNova_VH/BerkshireSwash_OFL.txt`).
- **Espinosa Nova & RotundaBoldAlt (Việt hóa):** Phiên bản SDF bổ sung dấu tiếng Việt phục vụ phi thương mại cho bản Việt hóa miễn phí *Pillars of Eternity II: Deadfire*.
