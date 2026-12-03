# Lab 04 – CSS Cơ Bản (Introduction to CSS)

Thư mục tổng hợp toàn bộ mã nguồn thực hành **Chương 3: CSS – Lab 04** thuộc học phần **Phát triển ứng dụng Thương mại điện tử** (UEH).

---

## 1. Thông tin sinh viên

- **Họ và tên:** Trần Ngọc Vân Nghi
- **Mã số sinh viên:** 87242020355
- **Lớp học phần:** 26C3INF50902701
- **GitHub cá nhân:** https://github.com/nghitran2801
- **GitHub Repository:** https://github.com/nghitran2801/PTUDTMDT_VanNghi

---

## 2. Mục tiêu thực hiện Lab 04

- Áp dụng CSS để định dạng giao diện, màu sắc, bố cục và tách biệt phần trình bày khỏi cấu trúc HTML.
- Phân biệt và vận dụng linh hoạt 3 cách nhúng CSS: Inline Style, Embedded Style Sheets và External Style Sheets.
- Thành thạo các nhóm bộ chọn CSS: Element, Class, ID, Attribute, Pseudo-class và Contextual Selectors.
- Hiểu rõ cơ chế kế thừa, nguyên tắc Cascade và độ ưu tiên (Specificity) của quy tắc CSS.
- Làm chủ CSS Reset, CSS Box Model (`content`, `padding`, `border`, `margin`), xử lý hình nền và kỹ thuật CSS Sprite (`background-position`).
- Xây dựng hệ thống cỡ chữ (`px`, `rem`), nhúng Google Fonts và trình bày đoạn văn chuyên nghiệp.
- Hoàn thiện trang chủ portfolio (`index.html`) và triển khai sản phẩm lên GitHub Pages.

---

## 3. Cấu trúc thư mục

```text
CSS-CoBan/
├── index.html                  # Trang chủ giới thiệu cá nhân, kiến thức & liên kết 13 Exercise
├── README.md                   # Tài liệu mô tả dự án Lab 04
├── css/
│   └── style.css               # File CSS định dạng giao diện trang chủ CSS-CoBan
├── images/
│   └── avatar.jpg              # Ảnh đại diện sinh viên
└── Lab04/
    ├── Exercise01/             # lab04-exercise01.html (Inline Style)
    ├── Exercise02/             # lab04-exercise02.html (Embedded Style Sheets)
    ├── Exercise03/             # lab04-exercise03.html + .css (External Style Sheets)
    ├── Exercise04/             # lab04-exercise04.html + .css (Element, Class, ID Selectors)
    ├── Exercise05/             # lab04-exercise05.html + .css (Attribute Selectors)
    ├── Exercise06/             # lab04-exercise06.html + .css (Pseudo Selectors & Lists)
    ├── Exercise07/             # lab04-exercise07.html + .css (Contextual Selectors)
    ├── Exercise08/             # lab04-exercise08.html + .css (CSS Cascade)
    ├── Exercise09/             # lab04-exercise09.html + .css (Borders, Margins & Padding)
    ├── Exercise10/             # lab04-exercise10.html + .css (Background Style & CSS Sprite)
    ├── Exercise11/             # lab04-exercise11.html + .css (CSS Font Sizes)
    ├── Exercise12/             # lab04-exercise12.html + .css (CSS Fonts – Google Fonts)
    ├── Exercise13/             # lab04-exercise13.html + .css (CSS Paragraphs)
    └── images/                 # Tài nguyên hình ảnh dùng chung cho các Exercise
        ├── central-park.jpg
        ├── glyphicons-halflings.png
        ├── gray-gradient.gif
        ├── large-central-park.jpg
        ├── flags/
        ├── social/
        └── square/
```

---

## 4. Mô tả nội dung các nhóm Exercise

| Nhóm bài thực hành | Các Exercise | Nội dung chính |
| :--- | :--- | :--- |
| **Nhóm 1** | Exercise 4.1 – 4.3 | Áp dụng Inline Styles (`style="..."`), Embedded Style Sheets (`<style>` trong `<head>`) và External Style Sheets (`<link rel="stylesheet">`). |
| **Nhóm 2** | Exercise 4.4 – 4.7 | Thực hành bộ chọn Element, Class, ID; bộ chọn thuộc tính `[title^="Calgary"]`; Pseudo-class liên kết (`:link`, `:visited`, `:hover`) với danh sách điều hướng ngang; và bộ chọn ngữ cảnh `h3~p`. |
| **Nhóm 3** | Exercise 4.8 – 4.10 | Kiểm chứng CSS Cascade & Specificity; áp dụng CSS Reset và Box Model (`margin`, `padding`, `border`); định dạng ảnh nền lặp ngang gradient và biểu tượng CSS Sprite (`background-position`). |
| **Nhóm 4** | Exercise 4.11 – 4.13 | Thiết lập cỡ chữ kết hợp `px` (fallback) và `rem`; nhúng Google Fonts (*Lobster*, *Lato*) qua HTTPS; định dạng đoạn văn với `text-align`, `text-indent`, `line-height`, `text-transform`, `letter-spacing` và `text-shadow`. |

---

## 5. Đường dẫn GitHub Pages

- **Trang chủ dự án (CV chính):** https://nghitran2801.github.io/PTUDTMDT_VanNghi/
- **Trang chủ Lab 04 – CSS Cơ Bản:** https://nghitran2801.github.io/PTUDTMDT_VanNghi/CSS-CoBan/
- **Ví dụ đường dẫn trực tiếp đến một Exercise:**
  - Exercise 4.1: https://nghitran2801.github.io/PTUDTMDT_VanNghi/CSS-CoBan/Lab04/Exercise01/lab04-exercise01.html
  - Exercise 4.10: https://nghitran2801.github.io/PTUDTMDT_VanNghi/CSS-CoBan/Lab04/Exercise10/lab04-exercise10.html
  - Exercise 4.13: https://nghitran2801.github.io/PTUDTMDT_VanNghi/CSS-CoBan/Lab04/Exercise13/lab04-exercise13.html

---

## 6. Hướng dẫn truy cập các bài thực hành

### Cách 1: Truy cập trực tuyến qua GitHub Pages
1. Mở liên kết trang chủ: https://nghitran2801.github.io/PTUDTMDT_VanNghi/CSS-CoBan/
2. Chọn bất kỳ bài tập nào trong mục **Danh sách và liên kết đến các Exercise** (từ Exercise 4.1 đến Exercise 4.13) để xem kết quả hiển thị trực tiếp.

### Cách 2: Chạy trực tiếp trên máy cá nhân (Local)
1. Clone repository về máy:
   ```bash
   git clone https://github.com/nghitran2801/PTUDTMDT_VanNghi.git
   ```
2. Mở file `CSS-CoBan/index.html` bằng trình duyệt web (Chrome, Edge, Firefox...) hoặc sử dụng tiện ích **Live Server** trong VS Code.
3. Nhấn vào các nút **Mở Exercise 4.x** để kiểm tra từng bài tập. Toàn bộ đường dẫn hình ảnh (`../images/...`) và file CSS đều là đường dẫn tương đối nên hoạt động ổn định cả ở môi trường local lẫn GitHub Pages.
