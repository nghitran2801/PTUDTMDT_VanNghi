let ten = "Trần Ngọc Vân Nghi"; 
let mssv = "87242020355";      

document.write("Tôi tên là " + ten + " – MSSV: " + mssv + " sẽ quyết tâm trở thành 1 anh hùng JS<br>");

// Bài 2: Khởi tạo chỉ số ban đầu và nâng cấp
let level = 1;
let xp = 0;
let skillPoints = 5;

level += 1;
xp = 150 * (level - 1) + 200;
skillPoints = skillPoints + xp / 10;

document.write(ten + " sẽ là Anh Hùng Javascript<br>");
document.write("Cấp độ hiện tại của bạn là " + level + "<br>");

// Bài 3: Tính toán và xuất 3 chỉ số strength, agility, intel
let strength = 0.6 * skillPoints + 0.1 * xp;
let agility = 0.2 * skillPoints + 0.2 * xp;
let intel = 0.2 * skillPoints + 10 * level;

document.write("Chỉ số strength của bạn là " + strength + "<br>");
document.write("Chỉ số agility của bạn là " + agility + "<br>");
document.write("Chỉ số intel của bạn là " + intel + "<br>");

// Lên cấp 3 và cộng thêm XP
level = 3;
xp += 200;
document.write("LEVEL UP! Chúc mừng bạn lên cấp 3! XP +200<br>");

// Quest 3 & 4: Xác nhận lại tên anh hùng
let tenNhap = prompt("Nhập lại tên anh hùng của bạn để xác nhận:");

if (ten === tenNhap) {
    document.write("Chính xác! Chào mừng anh hùng " + ten + " tiếp tục hành trình!<br>");
} else {
    intel -= 5;
    document.write("Bạn đã nhập sai tên của chính mình! Trí tuệ (intel) bị trừ 5 điểm.<br>");
}

// Chọn phân cấp nhân vật
let luachon = prompt(
    "Chọn phân cấp anh hùng của bạn:\n" +
    "a. Chiến Binh (+15 strength, -10 agility, -5 intel)\n" +
    "b. Sát Thủ (+15 agility, -10 strength, -5 intel)\n" +
    "c. Pháp Sư (+15 intel, -10 strength, -5 agility)"
);

let phanCap = "";

switch (luachon) {
    case "a":
    case "A":
        phanCap = "Chiến Binh";
        strength += 15;
        agility -= 10;
        intel -= 5;
        document.write("Bạn đã chọn phân cấp: Chiến Binh!<br>");
        break;
    case "b":
    case "B":
        phanCap = "Sát Thủ";
        agility += 15;
        strength -= 10;
        intel -= 5;
        document.write("Bạn đã chọn phân cấp: Sát Thủ!<br>");
        break;
    case "c":
    case "C":
        phanCap = "Pháp Sư";
        intel += 15;
        strength -= 10;
        agility -= 5;
        document.write("Bạn đã chọn phân cấp: Pháp Sư!<br>");
        break;
    default:
        phanCap = "Chưa chọn phân cấp hợp lệ";
        document.write("Lựa chọn không hợp lệ! Giữ nguyên các chỉ số hiện tại.<br>");
        break;
}

// Xuất toàn bộ hồ sơ và chỉ số sau khi chọn phân cấp
document.write("<hr>");
document.write("<h2>HỒ SƠ ANH HÙNG JAVASCRIPT</h2>");
document.write("Tên anh hùng: " + ten + "<br>");
document.write("MSSV: " + mssv + "<br>");
document.write("Phân cấp: " + phanCap + "<br>");
document.write("Cấp độ (Level): " + level + "<br>");
document.write("Kinh nghiệm (XP): " + xp + "<br>");
document.write("Điểm kỹ năng (Skill Points): " + skillPoints + "<br>");
document.write("Chỉ số strength: " + strength + "<br>");
document.write("Chỉ số agility: " + agility + "<br>");
document.write("Chỉ số intel: " + intel + "<br>");