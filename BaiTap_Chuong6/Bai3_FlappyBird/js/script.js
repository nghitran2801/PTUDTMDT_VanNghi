$(function () {
    // Khai báo các object
    var container     = $('#container');
    var bird          = $('#bird');
    var pole          = $('.pole');
    var pole_1        = $('#pole_1');
    var pole_2        = $('#pole_2');
    var score         = $('#score');
    var level_display = $('#level');
    var play_btn      = $('#play_btn');
    var restart_btn   = $('#restart_btn');
    var game_over_msg = $('#game_over_msg');
    var win_msg       = $('#win_msg');

    // Chuyển các thông tin của object sang dạng số INT
    var container_width       = parseInt(container.width(), 10);
    var container_height      = parseInt(container.height(), 10);
    var pole_initial_position = parseInt(pole.css('right'), 10);
    var pole_initial_height   = parseInt(pole.css('height'), 10);
    var bird_left             = parseInt(bird.css('left'), 10);
    var bird_height           = parseInt(bird.height(), 10);
    var speed                 = 10; // Tốc độ di chuyển ống khói

    // Một số trạng thái trong game
    var the_game         = null;
    var go_up            = false;
    var score_updated    = false;
    var game_started     = false;
    var game_over        = false;

    // Cấu hình Level và Interval
    // Level 1: Interval = 40 (0 - 4 điểm)
    // Level 2: Interval = 30 (5 - 19 điểm)
    // Level 3: Interval = 25 (20 - 39 điểm)
    // Level 4: Interval = 20 (40 - 49 điểm)
    // 50 điểm: Dừng game và hiển thị chiến thắng
    var WIN_SCORE        = 50;
    var current_level    = 1;
    var current_interval = 40;

    function getLevelConfig(currentScore) {
        if (currentScore >= 40) {
            return { level: 4, interval: 20 };
        } else if (currentScore >= 20) {
            return { level: 3, interval: 25 };
        } else if (currentScore >= 5) {
            return { level: 2, interval: 30 };
        }
        return { level: 1, interval: 40 };
    }

    // Cập nhật Level khi điểm thay đổi
    function updateLevel(newScore) {
        if (newScore >= WIN_SCORE) {
            win_the_game();
            return true; // Đã chiến thắng
        }

        var config = getLevelConfig(newScore);
        if (config.level !== current_level) {
            current_level = config.level;
            current_interval = config.interval;
            level_display.text('Level: ' + current_level);

            // Hiệu ứng nổi bật khi lên Level mới
            level_display.addClass('level-up');
            setTimeout(function () {
                level_display.removeClass('level-up');
            }, 500);

            // Khởi động lại vòng lặp game với interval mới
            clearInterval(the_game);
            playGame();
        }
        return false;
    }

    // Hàm bắt đầu / chạy vòng lặp game theo current_interval
    function playGame() {
        clearInterval(the_game);
        the_game = setInterval(function () {
            if (
                collision(bird, pole_1) || // Nếu chú chim va chạm với ống khói trên
                collision(bird, pole_2) || // Hoặc chú chim va chạm với ống khói dưới
                parseInt(bird.css('top'), 10) <= 0 || // Hoặc chú chim chạm trần khung game
                parseInt(bird.css('top'), 10) > container_height - bird_height // Hoặc chạm đáy khung game
            ) {
                stop_the_game(); // Chạy hàm thua game
            } else {
                // Lấy vị trí hiện tại của ống khói
                var pole_current_position = parseInt(pole.css('right'), 10);

                // Cập nhật điểm khi chú chim vượt qua 1 cặp ống khói
                if (pole_current_position > container_width - bird_left) {
                    if (score_updated === false) {
                        var newScore = parseInt(score.text(), 10) + 1;
                        score.text(newScore); // Cộng 1 điểm
                        score_updated = true;

                        // Kiểm tra tăng Level hoặc Chiến thắng (50 điểm)
                        if (updateLevel(newScore)) {
                            return;
                        }
                    }
                }

                // Kiểm tra các ống khói đã đi ra khỏi khung game
                if (pole_current_position > container_width) {
                    var new_height = Math.floor(Math.random() * 140) - 70;
                    // Tạo chiều cao ống khói ngẫu nhiên (vẫn giữ khoảng trống đều nhau)
                    pole_1.css('height', pole_initial_height + new_height);
                    pole_2.css('height', pole_initial_height - new_height);
                    score_updated = false;
                    pole_current_position = pole_initial_position;
                }

                // Di chuyển ống khói sang trái
                pole.css('right', pole_current_position + speed);

                // Nếu không nhấn phím điều khiển chú chim bay lên
                if (go_up === false) {
                    go_down(); // Di chuyển chú chim rơi xuống
                }
            }
        }, current_interval);
    }

    // Thay thế sự kiện mousedown bằng keydown: ArrowDown (keyCode = 40)
    $(document).on('keydown', function (e) {
        var key = e.which || e.keyCode;
        if (key === 40 || e.key === 'ArrowDown') {
            e.preventDefault(); // Ngăn trang web cuộn xuống khi nhấn ArrowDown
            if (game_started && !game_over && go_up === false) {
                up(); // Bay lên ngay khi vừa nhấn phím
                go_up = setInterval(up, 40);
            }
        }
    });

    // Khi nhả phím ArrowDown thì dừng bay lên
    $(document).on('keyup', function (e) {
        var key = e.which || e.keyCode;
        if (key === 40 || e.key === 'ArrowDown') {
            clearInterval(go_up);
            go_up = false;
        }
    });

    // Đảm bảo không bị kẹt phím nếu chuyển cửa sổ
    $(window).on('blur', function () {
        clearInterval(go_up);
        go_up = false;
    });

    // Khi nhấn vào nút Chơi game
    play_btn.on('click', function () {
        if (!game_started) {
            game_started = true;
            $(this).blur().hide();
            playGame();
        }
    });

    // Hàm di chuyển chú chim rơi xuống
    function go_down() {
        bird.css('top', parseInt(bird.css('top'), 10) + 10);
        bird.css('transform', 'rotate(25deg)');
    }

    // Hàm di chuyển chú chim bay lên
    function up() {
        if (game_over) {
            return;
        }
        bird.css('top', parseInt(bird.css('top'), 10) - 20);
        bird.css('transform', 'rotate(-15deg)');
    }

    // Hàm dừng game khi thua
    function stop_the_game() {
        clearInterval(the_game);
        clearInterval(go_up);
        go_up = false;
        game_over = true;
        game_over_msg.fadeIn(200);
        restart_btn.slideDown();
    }

    // Hàm dừng game và hiển thị chiến thắng khi đạt 50 điểm
    function win_the_game() {
        clearInterval(the_game);
        clearInterval(go_up);
        go_up = false;
        game_over = true;
        bird.css('transform', 'rotate(0deg)');
        win_msg.fadeIn(200);
        restart_btn.slideDown();
    }

    // Khi click vào nút Chơi lại
    restart_btn.on('click', function () {
        location.reload();
    });

    // Hàm kiểm tra va chạm giữa 2 object
    function collision($div1, $div2) {
        var x1 = $div1.offset().left;
        var y1 = $div1.offset().top;
        var h1 = $div1.outerHeight(true);
        var w1 = $div1.outerWidth(true);
        var b1 = y1 + h1;
        var r1 = x1 + w1;

        var x2 = $div2.offset().left;
        var y2 = $div2.offset().top;
        var h2 = $div2.outerHeight(true);
        var w2 = $div2.outerWidth(true);
        var b2 = y2 + h2;
        var r2 = x2 + w2;

        if (b1 < y2 || y1 > b2 || r1 < x2 || x1 > r2) {
            return false;
        }
        return true;
    }
});
