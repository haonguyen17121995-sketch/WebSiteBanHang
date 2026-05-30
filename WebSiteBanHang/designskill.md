# SEAFOOD_DESIGN_SKILL.md
> Skill dành cho AI Agents — Thiết kế website bán hải sản online cao cấp
> Nghiên cứu từ: The Fish Society (UK), Rodney's Oyster House, Seafood by Aruna, Aesop, Luminaire Co., premium food ecommerce 2025–2026

---

## 1. TRIẾT LÝ THIẾT KẾ (Design Philosophy)

Website bán hải sản không phải là một cửa hàng tạp hoá — đây là trải nghiệm của **biển cả, sự tươi sống, và niềm tin**. Mỗi pixel phải truyền tải cảm giác: *"Hải sản ở đây tươi nhất, chất lượng nhất, đáng đồng tiền nhất."*

### Nguyên tắc cốt lõi
- **Tươi sống trước, bán hàng sau** — Người dùng mua bằng mắt trước. Ảnh sản phẩm > mọi thứ khác.
- **Tin tưởng là conversion** — Nguồn gốc rõ ràng, ngư dân thật, chứng nhận thật = tỉ lệ chuyển đổi cao.
- **Tốc độ = tiền** — Load chậm 1 giây = mất 7% conversion (nghiên cứu Google). Seafood ecommerce cần Core Web Vitals xanh.
- **Mobile-first tuyệt đối** — 70%+ traffic đến từ điện thoại. Thiết kế mobile trước, desktop sau.

---

## 2. BỐ CỤC TRANG CHỦ (Homepage Layout — Golden Structure)

Thứ tự các section PHẢI tuân theo tâm lý mua hàng:

```
[1] HERO — Cảm xúc + CTA mạnh          (100vh)
[2] TRUST BAR — Cam kết tươi/nhanh      (60px)
[3] DANH MỤC SẢN PHẨM — Khám phá       (400–500px)
[4] SẢN PHẨM NỔI BẬT — Bestsellers     (600px)
[5] STORY / NGUỒN GỐC — Xây dựng tin   (500px)
[6] SOCIAL PROOF — Review + UGC         (400px)
[7] HOW IT WORKS — Quy trình 3 bước     (300px)
[8] NEWSLETTER / LOYALTY               (200px)
[9] FOOTER                             (300px)
```

### Chi tiết từng section:

#### [1] HERO SECTION
- **Ảnh nền**: Full-bleed, độ phân giải cao — hải sản tươi trên đá, nước biển, ánh sáng tự nhiên. KHÔNG dùng ảnh stock rẻ tiền.
- **Overlay**: Gradient tối từ dưới lên (rgba 0,0,0,0.3 → 0.6) để text dễ đọc
- **Headline**: Tối đa 6 từ, cỡ lớn (clamp 3rem–6rem), font serif hoặc display mạnh
- **Sub-headline**: 1 câu ngắn về USP (giao trong 2h, đánh bắt sáng nay, ...)
- **CTA**: 1 nút duy nhất, màu nổi bật, text action ("Mua ngay", "Khám phá hải sản")
- **Animation**: Parallax nhẹ hoặc subtle zoom khi scroll

#### [2] TRUST BAR (Sticky sau khi scroll qua Hero)
4 icon + text ngang hàng:
```
🐟 Đánh bắt trong ngày  |  ❄️ Giao lạnh tận nơi  |  ✅ Kiểm định VSATTP  |  🔄 Đổi trả 24h
```
- Background: màu thương hiệu đậm hoặc trắng với border
- Font: medium, uppercase, letter-spacing rộng
- Sticky position khi scroll xuống

#### [3] DANH MỤC SẢN PHẨM
- Grid 2 cột (mobile) / 4–5 cột (desktop)
- Mỗi card: ảnh vuông hoặc 4:3, tên danh mục, số sản phẩm
- Hover effect: scale(1.03) + shadow + overlay với màu thương hiệu
- Danh mục gợi ý: Tôm | Cua & Ghẹ | Cá | Mực & Bạch tuộc | Combo | Đặc sản

#### [4] SẢN PHẨM NỔI BẬT
- Layout: Horizontal scroll (mobile) / Grid 3–4 cột (desktop)
- Product card PHẢI có:
  - Badge: "Bán chạy" / "Mới về" / "Đặc sản" (màu đỏ/cam/xanh lam)
  - Giá gốc + Giá sale (nếu có)
  - Rating sao + số đánh giá
  - Nút "Thêm vào giỏ" — xuất hiện khi hover (desktop) / luôn hiển thị (mobile)
  - Thông tin tươi: "Giao hôm nay trước 10h"

#### [5] STORY / NGUỒN GỐC
- Layout: 2 cột — ảnh trái (ngư dân, biển, đánh bắt thực tế) + text phải
- Kể câu chuyện: tên vùng biển, tên ngư dân, phương pháp đánh bắt
- Dẫn chứng cụ thể: "Tôm từ vịnh Phan Thiết, đánh bắt bằng lưới thủ công"
- CTA: "Tìm hiểu thêm về nguồn gốc"

#### [6] SOCIAL PROOF
- 3–5 review có ảnh thật, tên thật, ngày đặt hàng
- Tích hợp: Google Reviews / Shopee rating
- UGC section: "Khách hàng của chúng tôi nấu gì?" — grid ảnh từ Instagram

#### [7] HOW IT WORKS
- 3 bước dạng icon + số thứ tự:
  ```
  1. Chọn hải sản → 2. Đặt trước 10h → 3. Nhận tươi nguyên ngày
  ```
- Nền khác biệt (màu nhạt hoặc pattern sóng nhẹ)

---

## 3. PALETTE MÀU (Color System)

### Hướng Cao Cấp — "Ocean Luxury"
```css
:root {
  --color-deep:     #0A2540;   /* Navy đậm — trust, depth */
  --color-ocean:    #1B6CA8;   /* Xanh biển — brand chính */
  --color-foam:     #E8F4FD;   /* Xanh nhạt — background nhẹ */
  --color-coral:    #E85D26;   /* Cam san hô — CTA, badge nổi bật */
  --color-gold:     #C9A84C;   /* Vàng đồng — premium accent */
  --color-white:    #FAFAFA;
  --color-text:     #1A1A2E;
  --color-muted:    #6B7280;
}
```

### Hướng Tươi Sống — "Fresh Market"
```css
:root {
  --color-primary:  #006D5B;   /* Xanh ngọc đậm — tươi, tự nhiên */
  --color-accent:   #FF6B35;   /* Cam nóng — CTA */
  --color-ice:      #F0F9F7;   /* Xanh đá lạnh — background */
  --color-dark:     #1C2B2D;   /* Đen xanh — text */
  --color-sand:     #F5ECD7;   /* Be cát — section break */
}
```

**Quy tắc màu:**
- 60% màu nền trung tính (trắng/kem/ice)
- 30% màu thương hiệu chính
- 10% màu accent cho CTA và điểm nhấn

---

## 4. TYPOGRAPHY SYSTEM

### Font Stack (Gợi ý theo phong cách):

| Phong cách | Display/Heading | Body | Weight combo |
|---|---|---|---|
| Luxury | `Cormorant Garamond` | `Jost` | 300/400/600 |
| Bold & Fresh | `Syne` | `DM Sans` | 700/400 |
| Editorial | `Playfair Display` | `Source Serif 4` | 700/400 |
| Modern Clean | `Cabinet Grotesk` | `Inter` | 800/400 |

**Không dùng:** Arial, Roboto, generic system fonts — chúng làm web trông rẻ tiền.

### Thang kích thước (Fluid Typography):
```css
--text-xs:   clamp(0.75rem, 1.5vw, 0.875rem);
--text-sm:   clamp(0.875rem, 2vw, 1rem);
--text-base: clamp(1rem, 2.5vw, 1.125rem);
--text-lg:   clamp(1.125rem, 3vw, 1.25rem);
--text-xl:   clamp(1.5rem, 4vw, 2rem);
--text-2xl:  clamp(2rem, 5vw, 3rem);
--text-hero: clamp(2.5rem, 7vw, 5.5rem);
```

---

## 5. PRODUCT CARD — Công thức chuẩn

```
┌─────────────────────────────┐
│  [Badge: Bán chạy]          │
│                             │
│     [ẢNH SẢN PHẨM]         │  ← tỉ lệ 4:3 hoặc vuông
│     (hover → zoom 1.05x)    │
│                             │
│  [Tên sản phẩm — 2 dòng]   │  ← font 16px bold
│  [Xuất xứ: Phan Thiết]      │  ← font 12px muted, icon 📍
│                             │
│  ⭐⭐⭐⭐⭐ (4.8) 128 đánh giá  │
│                             │
│  ~~280.000đ~~ 240.000đ/kg  │  ← giá sale + giá gốc gạch
│                             │
│  [+ Thêm vào giỏ hàng]     │  ← full width, màu accent
│  [🔔 Giao hôm nay trước 3h] │  ← urgency micro-copy
└─────────────────────────────┘
```

---

## 6. MICRO-INTERACTIONS & ANIMATIONS

### Phải có:
- **Add to cart**: Button morph → spinner → checkmark → badge giỏ hàng +1
- **Product hover**: Image zoom (scale 1.05) + nút "Thêm vào giỏ" slide up từ dưới
- **Section reveal**: `animation: fadeInUp 0.6s ease` với `animation-delay` tăng dần (stagger)
- **Cart sidebar**: Slide in từ phải, backdrop blur overlay
- **Toast notification**: "Đã thêm Tôm sú 1kg vào giỏ" — xuất hiện góc trên phải

### Hiệu ứng nền tùy chọn (ambient):
- Subtle wave pattern SVG trên hero
- CSS grain overlay (noise 3–5%) trên dark sections
- Floating bubble/particle animation cho section story

---

## 7. TRANG SẢN PHẨM (Product Detail Page)

### Layout chuẩn:
```
[Breadcrumb: Trang chủ > Tôm > Tôm sú loại 1]

LEFT (55%):                    RIGHT (45%):
┌──────────────────┐           ┌──────────────────┐
│  Image gallery   │           │  Tên sản phẩm    │
│  (main + thumbs) │           │  Rating + Reviews │
│  Zoom on hover   │           │  Chọn size/loại  │
└──────────────────┘           │  Giá             │
                               │  Số lượng        │
                               │  [MUA NGAY]      │
                               │  [THÊM VÀO GIỎ]  │
                               │  ─────────────── │
                               │  ✅ Tươi 100%    │
                               │  🚚 Giao trong 2h│
                               │  🔄 Đổi trả 24h  │
                               └──────────────────┘

[Tabs: Mô tả | Dinh dưỡng | Cách chế biến | Đánh giá (128)]
[Sản phẩm liên quan — horizontal scroll]
[Đã xem gần đây]
```

---

## 8. TRANG DANH MỤC (Category Page)

### Filter sidebar (desktop) / Bottom sheet (mobile):
- Lọc theo: Loại hải sản | Vùng biển | Giá tiền | Trạng thái (còn hàng/sale)
- Sort: Phổ biến nhất | Mới nhất | Giá tăng/giảm
- Active filter tags hiển thị dưới search bar với nút ✕ xóa từng filter

### Grid layout:
- Desktop: 3–4 cột
- Tablet: 2–3 cột  
- Mobile: 2 cột (KHÔNG dùng 1 cột — lãng phí không gian)

---

## 9. TRANG CHECKOUT — Tối giản hoá friction

**3 bước, 1 trang (Step indicator rõ ràng):**
```
[1. Giỏ hàng] → [2. Thông tin giao hàng] → [3. Thanh toán]
```

### Checklist chống bỏ giỏ hàng:
- [ ] Hiển thị ảnh thumbnail sản phẩm trong suốt quá trình checkout
- [ ] Guest checkout (không bắt đăng ký)
- [ ] Autofill địa chỉ từ GPS
- [ ] Nhiều phương thức thanh toán: COD | VNPAY | MoMo | ZaloPay | Thẻ ngân hàng
- [ ] Progress bar rõ ràng
- [ ] Trust badges tại bước thanh toán
- [ ] Nút "Quay lại" rõ ràng (không bẫy người dùng)

---

## 10. RESPONSIVE BREAKPOINTS

```css
/* Mobile first */
@media (min-width: 640px)  { /* sm: tablet nhỏ */ }
@media (min-width: 768px)  { /* md: tablet */ }
@media (min-width: 1024px) { /* lg: laptop */ }
@media (min-width: 1280px) { /* xl: desktop */ }
@media (min-width: 1536px) { /* 2xl: large monitor */ }
```

**Mobile-specific rules:**
- Touch targets tối thiểu 44×44px
- Bottom navigation bar cho mobile (Home | Danh mục | Giỏ hàng | Tài khoản)
- Sticky "Thêm vào giỏ" button ở bottom khi xem product detail
- Swipe gestures cho image gallery

---

## 11. PHOTOGRAPHY GUIDELINES (Hướng dẫn ảnh)

### Ảnh sản phẩm:
- **Background**: Trắng thuần hoặc xám nhạt (để trên web sạch)
- **Góc chụp**: 45° từ trên xuống (overhead) hoặc 3/4 góc nghiêng
- **Ánh sáng**: Natural light hoặc studio soft box — KHÔNG flash trực tiếp
- **Props**: Đá viên, lá chuối, chanh, rau mùi — tăng cảm giác tươi
- **Phong cách**: Ảnh nghiêng để thấy độ dày, ảnh cận để thấy kết cấu

### Ảnh lifestyle (hero, story):
- Ngư dân thật, biển thật, không dùng ảnh stock
- Màu warm-teal tone (Lightroom preset: highlight xanh, shadow warm)
- Blur hậu cảnh f/2.8 hoặc thấp hơn

---

## 12. COPY WRITING RULES (Quy tắc nội dung)

### Headlines phải truyền cảm xúc:
- ❌ "Mua hải sản online giá rẻ"
- ✅ "Sáng đánh bắt, chiều có mặt tại bếp nhà bạn"

### Product descriptions:
- Luôn bắt đầu bằng **xuất xứ** + **phương thức đánh bắt**
- Nêu **trọng lượng thực** không tính nước đá
- Gợi ý **cách chế biến** 2–3 món
- Format: 3–5 dòng ngắn gọn, dễ scan

### Micro-copy tạo urgency (không fake):
- "Còn 12 kg — cập nhật lúc 8:30 sáng nay"
- "Đặt trước 10h nhận ngay chiều nay"
- "47 người đang xem sản phẩm này"

---

## 13. TRUST SIGNALS (Yếu tố tin tưởng — quan trọng nhất)

Theo nghiên cứu: 75% độ tin cậy của website phụ thuộc vào thiết kế. Phải tích hợp:

- [ ] **Chứng nhận**: VSATTP, VietGAP, HACCP — logo nổi bật ở footer + product page
- [ ] **Địa chỉ kho/cơ sở**: Google Maps embed thực
- [ ] **Hotline**: Số điện thoại thực, giờ hoạt động rõ ràng
- [ ] **Livestream**: Link Facebook/TikTok live đánh bắt hoặc kho hàng
- [ ] **Reviews**: Không filter — hiển thị cả 3–4 sao để tăng authenticity
- [ ] **Chính sách rõ ràng**: Đổi trả, bảo quản, giao hàng — trang riêng dễ tìm

---

## 14. PERFORMANCE STANDARDS

| Metric | Mục tiêu | Lý do |
|---|---|---|
| LCP (Largest Contentful Paint) | < 2.5s | Xếp hạng Google |
| CLS (Cumulative Layout Shift) | < 0.1 | Không nhảy layout |
| FID / INP | < 100ms | Responsive ngay |
| Mobile PageSpeed | > 80 | 70% traffic mobile |
| Ảnh sản phẩm | WebP, lazy load | Tiết kiệm bandwidth |

---

## 15. KHI XÂY DỰNG TRANG — CHECKLIST CHO AI AGENT

Trước khi render/code bất kỳ trang nào, agent phải xác nhận:

```
□ Palette màu đã chọn (Ocean Luxury hoặc Fresh Market hoặc custom)?
□ Font đã import từ Google Fonts hoặc local?
□ Hero section có ảnh full-bleed, không placeholder?
□ CTA button màu accent, không cùng màu với nền?
□ Trust bar hiển thị ngay sau hero?
□ Product cards có badge + rating + urgency text?
□ Mobile layout được kiểm tra (min-width: 320px)?
□ Animations dùng CSS transform (không dùng margin/top để animate)?
□ Tất cả font-size dùng clamp() cho fluid typography?
□ Checkout flow ≤ 3 bước?
```

---

## 16. ANTI-PATTERNS — TUYỆT ĐỐI KHÔNG LÀM

- ❌ Background trắng thuần + text đen không có hierarchy → trông rẻ tiền
- ❌ Dùng ảnh stock hải sản chất lượng thấp, có watermark
- ❌ Auto-play video có âm thanh
- ❌ Pop-up đăng ký email ngay khi vào trang
- ❌ Bắt buộc đăng ký để xem giá
- ❌ Carousel/slider tự động quá nhanh
- ❌ Font size < 14px trên mobile
- ❌ Nút CTA màu xám hoặc outline-only
- ❌ Loading spinner không có timeout/fallback
- ❌ Fake "đang xem cùng bạn" nếu không có data thực

---

## 17. INSPIRATION REFERENCES

| Website | Điểm học được |
|---|---|
| **thefishsociety.co.uk** | Storytelling theo mùa, content + commerce kết hợp |
| **rodneysoysterhouse.com** | Vibrant coastal color, bold typography |
| **aesop.com** | Editorial layout, lifestyle > product push |
| **luminaireco.com** | Grid-based luxury, photography dominates |
| **Seafood by Aruna** | Origin transparency, supply chain storytelling |

---

*Skill version: 1.0 — Nghiên cứu & tổng hợp bởi Claude, May 2026*
*Dành cho: AI Agents xây dựng website hải sản online cao cấp tại thị trường Việt Nam*