/* ============================================================
   GlowUp Cosmetics - Shared jQuery 1.12.4 Interactive Logic
   ============================================================ */
(function ($) {
  'use strict';

  var PRODUCTS = {
    'serum-vitamin-c': {
      id: 'serum-vitamin-c',
      name: 'Serum Vitamin C GlowUp 15% Brightening',
      brand: 'GlowUp Lab',
      category: 'Serum dưỡng da',
      navGroup: 'cham-soc-da',
      salePrice: 485000,
      origPrice: 620000,
      discount: '-22%',
      rating: '4.9',
      reviewsCount: 128,
      shortDesc: 'Tinh chất Vitamin C nguyên chất 15% giúp làm sáng da, mờ thâm nám và chống oxy hóa vượt trội.',
      ingredients: 'L-Ascorbic Acid 15% (Vitamin C tinh khiết), Ferulic Acid 0.5%, Vitamin E (Tocopherol 1%), Hyaluronic Acid đa phân tử, Chiết xuất cam thảo và Niacinamide 2%. Không cồn khô, không paraben, phù hợp cho da xỉn màu và thâm mụn.',
      variants: [
        'Bản Tiêu chuẩn - Da thường & Hỗn hợp',
        'Bản Dịu nhẹ - Da nhạy cảm (10% C)',
        'Bản Chuyên sâu - Giảm thâm nám (15% C + E)'
      ],
      volumes: {
        '30ml': { sale: 485000, orig: 620000 },
        '50ml': { sale: 690000, orig: 880000 },
        '100ml': { sale: 1150000, orig: 1450000 }
      },
      images: [
        'images/product-serum.jpg',
        'images/detail-texture.jpg',
        'images/detail-flatlay.jpg',
        'images/product-moisturizer.jpg'
      ]
    },
    'kem-chong-nang-anessa': {
      id: 'kem-chong-nang-anessa',
      name: 'Kem chống nắng Anessa Perfect UV Milk SPF50+',
      brand: 'Anessa',
      category: 'Kem chống nắng',
      navGroup: 'chong-nang',
      salePrice: 545000,
      origPrice: 675000,
      discount: '-19%',
      rating: '4.8',
      reviewsCount: 215,
      shortDesc: 'Sữa chống nắng kiềm dầu bảo vệ tối ưu SPF50+ PA++++, chống trôi nước và mồ hôi suốt 8 giờ.',
      ingredients: 'Zinc Oxide, Titanium Dioxide, Công nghệ Auto Booster tăng cường màng lọc UV khi gặp nhiệt và ẩm, Collagen biển, Super Hyaluronic Acid và chiết xuất trà xanh Uji Kyoto giúp dưỡng ẩm mịn mượt không nhờn rít.',
      variants: [
        'Bản Vàng Gold - Kiềm dầu, Chống trôi (Da dầu/Hỗn hợp)',
        'Bản Hồng Mild - Không cồn, Không hương liệu (Da nhạy cảm)',
        'Bản Gel Dưỡng Ẩm - Hiệu ứng căng bóng'
      ],
      volumes: {
        '30ml': { sale: 360000, orig: 450000 },
        '50ml': { sale: 545000, orig: 695000 },
        '100ml': { sale: 920000, orig: 1180000 }
      },
      images: [
        'images/product-sunscreen.jpg',
        'images/detail-flatlay.jpg',
        'images/detail-texture.jpg',
        'images/product-serum.jpg'
      ]
    },
    'nuoc-tay-trang-bioderma': {
      id: 'nuoc-tay-trang-bioderma',
      name: 'Nước tẩy trang Bioderma Sensibio H2O',
      brand: 'Bioderma',
      category: 'Tẩy trang',
      navGroup: 'cham-soc-da',
      salePrice: 389000,
      origPrice: 495000,
      discount: '-21%',
      rating: '4.8',
      reviewsCount: 342,
      shortDesc: 'Nước tẩy trang công nghệ Micellar dịu nhẹ cho da nhạy cảm, làm sạch lớp trang điểm và bụi mịn PM2.5.',
      ingredients: 'Nước tinh khiết chuẩn dược phẩm, Các hạt Micelle tương thích sinh học với màng tế bào da, Phức hợp đường D.A.F độc quyền tăng ngưỡng dung nạp, Chiết xuất dưa leo làm dịu tức thì. Độ pH 5.5 sinh lý.',
      variants: [
        'Sensibio H2O (Nắp hồng) - Da nhạy cảm & Da khô',
        'Sébium H2O (Nắp xanh lá) - Da dầu & Da mụn',
        'Hydrabio H2O (Nắp xanh dương) - Da thiếu ẩm'
      ],
      volumes: {
        '30ml': { sale: 145000, orig: 190000 },
        '50ml': { sale: 235000, orig: 295000 },
        '100ml': { sale: 389000, orig: 495000 }
      },
      images: [
        'images/product-micellar.jpg',
        'images/detail-flatlay.jpg',
        'images/product-cleanser.jpg',
        'images/detail-texture.jpg'
      ]
    },
    'son-kem-li-3ce': {
      id: 'son-kem-li-3ce',
      name: 'Son kem lì 3CE Velvet Lip Tint',
      brand: '3CE Stylenanda',
      category: 'Son môi',
      navGroup: 'trang-diem',
      salePrice: 289000,
      origPrice: 360000,
      discount: '-20%',
      rating: '4.8',
      reviewsCount: 196,
      shortDesc: 'Chất son kem nhung mịn nhẹ môi, lên màu chuẩn ngay lần lướt đầu tiên, che phủ rãnh môi hoàn hảo.',
      ingredients: 'Dimethicone tạo hiệu ứng mờ lì nhung mượt, Tinh dầu nụ tầm xuân (Rosehip Oil), Dầu hạt mắc ca, Chiết xuất hoa cúc Calendula dưỡng mềm môi không gây khô tróc suốt cả ngày.',
      variants: [
        '#Daffodil - Đỏ đất trầm quyến rũ',
        '#Taupe - Đỏ nâu gạch thời thượng',
        '#Going Right - Cam hồng đất ngọt ngào',
        '#Speak Up - Đỏ mận chín tôn da'
      ],
      volumes: {
        '30ml': { sale: 289000, orig: 360000 },
        '50ml': { sale: 420000, orig: 520000 },
        '100ml': { sale: 750000, orig: 950000 }
      },
      images: [
        'images/product-lipstick.jpg',
        'images/detail-flatlay.jpg',
        'images/detail-texture.jpg',
        'images/product-serum.jpg'
      ]
    },
    'kem-duong-am-cerave': {
      id: 'kem-duong-am-cerave',
      name: 'Kem dưỡng ẩm CeraVe Moisturizing Cream',
      brand: 'CeraVe',
      category: 'Serum dưỡng da',
      navGroup: 'cham-soc-da',
      salePrice: 345000,
      origPrice: 420000,
      discount: '-18%',
      rating: '4.9',
      reviewsCount: 274,
      shortDesc: 'Kem dưỡng phục hồi hàng rào bảo vệ da với 3 Ceramides thiết yếu và công nghệ khóa ẩm MVE 24 giờ.',
      ingredients: '3 loại Ceramides thiết yếu (Ceramide NP, AP, EOP), Hyaluronic Acid cấp ẩm sâu, Glycerin, Petrolatum lành tính và Công nghệ MVE giải phóng dưỡng chất liên tục trong 24h. Không hương liệu, không gây bít tắc lỗ chân lông.',
      variants: [
        'Bản Cream - Da khô đến rất khô',
        'Bản Lotion - Kết cấu mỏng nhẹ (Da thường & Hỗn hợp)',
        'Bản PM Facial - Dưỡng đêm kèm Niacinamide'
      ],
      volumes: {
        '30ml': { sale: 210000, orig: 265000 },
        '50ml': { sale: 345000, orig: 430000 },
        '100ml': { sale: 520000, orig: 650000 }
      },
      images: [
        'images/product-moisturizer.jpg',
        'images/detail-flatlay.jpg',
        'images/detail-texture.jpg',
        'images/product-cleanser.jpg'
      ]
    },
    'sua-rua-mat-la-roche-posay': {
      id: 'sua-rua-mat-la-roche-posay',
      name: 'Sữa rửa mặt La Roche-Posay Effaclar Gel',
      brand: 'La Roche-Posay',
      category: 'Sữa rửa mặt',
      navGroup: 'cham-soc-da',
      salePrice: 415000,
      origPrice: 525000,
      discount: '-21%',
      rating: '4.9',
      reviewsCount: 310,
      shortDesc: 'Gel rửa mặt tạo bọt dịu nhẹ dành cho da dầu mụn, làm sạch sâu bã nhờn nhưng vẫn giữ độ ẩm tự nhiên.',
      ingredients: 'Nước khoáng La Roche-Posay giàu Selenium làm dịu và giảm kích ứng, Kẽm PCA (Zinc Pidolate) kiểm soát bã nhờn và hỗ trợ giảm mụn, độ pH 5.5 lý tưởng. Không xà phòng, không cồn, không chất tạo màu.',
      variants: [
        'Effaclar Gel Xanh - Da dầu & Da mụn nhạy cảm',
        'Toleriane Caring Wash - Da khô & Da nhạy cảm',
        'Effaclar Micro-Peeling - Da mụn đầu đen & Thâm'
      ],
      volumes: {
        '30ml': { sale: 195000, orig: 250000 },
        '50ml': { sale: 295000, orig: 375000 },
        '100ml': { sale: 415000, orig: 525000 }
      },
      images: [
        'images/product-cleanser.jpg',
        'images/detail-flatlay.jpg',
        'images/product-micellar.jpg',
        'images/detail-texture.jpg'
      ]
    }
  };

  function formatVND(amount) {
    return amount.toString().replace(/\B(?=(\d{3})+(?!\d))/g, '.') + 'đ';
  }

  function showToast(message, type) {
    var $toast = $('#glowupToast');
    if (!$toast.length) {
      $toast = $('<div id="glowupToast" class="alert alert-success" role="alert"></div>').appendTo('body');
    }
    $toast
      .removeClass('alert-success alert-info alert-warning alert-danger')
      .addClass('alert-' + (type || 'success'))
      .html('<button type="button" class="close" aria-label="Close"><span aria-hidden="true">&times;</span></button>' + message)
      .stop(true, true)
      .fadeIn(220);

    $toast.find('.close').off('click').on('click', function () {
      $toast.fadeOut(180);
    });

    clearTimeout($toast.data('timer'));
    $toast.data('timer', setTimeout(function () {
      $toast.fadeOut(300);
    }, 3800));
  }

  function initCartBadge() {
    var savedCount = sessionStorage.getItem('glowup_cart_count');
    var count = savedCount ? parseInt(savedCount, 10) : 4;
    if (isNaN(count) || count < 0) count = 4;
    $('.js-cart-count').text(count);
  }

  function incrementCart(qty) {
    var current = parseInt($('.js-cart-count').first().text(), 10) || 4;
    var next = current + (qty || 1);
    sessionStorage.setItem('glowup_cart_count', next);
    $('.js-cart-count').text(next);
  }

  function getQueryParam(key) {
    var search = window.location.search.substring(1);
    if (!search) return null;
    var pairs = search.split('&');
    for (var i = 0; i < pairs.length; i++) {
      var kv = pairs[i].split('=');
      if (decodeURIComponent(kv[0]) === key) {
        return decodeURIComponent(kv[1] || '');
      }
    }
    return null;
  }

  function initSignInModal() {
    $('#signInForm').on('submit', function (e) {
      e.preventDefault();
      var email = $.trim($('#loginEmail').val());
      var pass = $.trim($('#loginPassword').val());
      if (!email || !pass) {
        showToast('Vui lòng nhập đầy đủ Email và Mật khẩu!', 'warning');
        return;
      }
      $('#signInModal').modal('hide');
      $('.js-signin-btn').html('<span class="glyphicon glyphicon-ok-circle"></span> ' + email.split('@')[0]);
      showToast('Chào mừng <strong>' + email + '</strong> đã đăng nhập vào GlowUp Cosmetics!', 'success');
    });
  }

  function initGlobalSearch() {
    $('.js-search-form').on('submit', function (e) {
      e.preventDefault();
      var q = $.trim($(this).find('input[type="text"], input[type="search"]').val());
      if ($('#productGrid').length) {
        filterProductsByKeyword(q);
      } else {
        window.location.href = 'ecommerce.html' + (q ? '?q=' + encodeURIComponent(q) : '');
      }
    });
  }

  function filterProductsByKeyword(keyword) {
    var term = (keyword || '').toLowerCase();
    var visibleCount = 0;
    $('#productGrid .js-product-item').each(function () {
      var text = $(this).text().toLowerCase();
      if (!term || text.indexOf(term) !== -1) {
        $(this).show();
        visibleCount++;
      } else {
        $(this).hide();
      }
    });
    $('#activeFilterLabel').text(term ? 'Kết quả tìm kiếm: "' + keyword + '"' : 'Sản phẩm nổi bật');
    $('#noProductAlert').toggle(visibleCount === 0);
  }

  /* ---------- Homepage Logic ---------- */
  function initHomePage() {
    if (!$('#productGrid').length) return;

    function filterByCategory(cat, label) {
      var visible = 0;
      $('#productGrid .js-product-item').each(function () {
        var itemCat = $(this).data('category');
        var itemNav = $(this).data('nav-group');
        if (cat === 'all' || itemCat === cat || itemNav === cat) {
          $(this).fadeIn(180);
          visible++;
        } else {
          $(this).hide();
        }
      });
      $('#activeFilterLabel').text(label || 'Sản phẩm nổi bật');
      $('#noProductAlert').toggle(visible === 0);
    }

    $('#categorySidebar .list-group-item').on('click', function (e) {
      e.preventDefault();
      var $item = $(this);
      var cat = $item.data('category');
      if ($item.hasClass('active')) {
        $item.removeClass('active');
        filterByCategory('all', 'Tất cả sản phẩm mỹ phẩm (6)');
      } else {
        $('#categorySidebar .list-group-item').removeClass('active');
        $item.addClass('active');
        filterByCategory(cat, 'Danh mục: ' + $item.data('label'));
      }
    });

    $('.js-nav-category').on('click', function (e) {
      e.preventDefault();
      var group = $(this).data('nav-group');
      var label = $(this).text();
      $('#categorySidebar .list-group-item').removeClass('active');
      $('.navbar-nav > li').removeClass('active');
      $(this).parent('li').addClass('active');
      filterByCategory(group, 'Bộ sưu tập: ' + label);
      $('html, body').animate({ scrollTop: $('#productSection').offset().top - 80 }, 400);
    });

    $('#resetFilterBtn').on('click', function (e) {
      e.preventDefault();
      $('#categorySidebar .list-group-item').removeClass('active');
      $('.js-search-form input').val('');
      filterByCategory('all', 'Sản phẩm nổi bật');
    });

    var initialQ = getQueryParam('q');
    var initialNav = getQueryParam('cat');
    if (initialQ) {
      $('.js-search-form input').val(initialQ);
      filterProductsByKeyword(initialQ);
    } else if (initialNav) {
      var navMap = {
        'cham-soc-da': 'Chăm sóc da',
        'trang-diem': 'Trang điểm',
        'chong-nang': 'Chống nắng'
      };
      filterByCategory(initialNav, 'Bộ sưu tập: ' + (navMap[initialNav] || initialNav));
    }
  }

  /* ---------- Detail Page Logic ---------- */
  function initDetailPage() {
    if (!$('#productDetailPage').length) return;

    var prodId = getQueryParam('id') || 'serum-vitamin-c';
    var product = PRODUCTS[prodId] || PRODUCTS['serum-vitamin-c'];

    // Helper: derive HD original image path (images/foo.jpg -> images/hd/foo.jpg)
    function toHdPath(src) {
      return src.replace(/^images\//, 'images/hd/');
    }

    // Populate product details
    document.title = product.name + ' - GlowUp Cosmetics';
    $('#breadcrumbProductName').text(product.name);
    $('#detailCategoryTag').text(product.category + ' • ' + product.brand);
    $('#detailTitle').text(product.name);
    $('#detailRatingText').text(product.rating + ' / 5 (' + product.reviewsCount + ' đánh giá)');
    $('#detailIngredients').text(product.ingredients);
    $('#detailShortDesc').text(product.shortDesc);

    // Update kartik-v/bootstrap-star-rating for product header
    var $detailRating = $('#detailRatingInput');
    if ($detailRating.length) {
      $detailRating.val(product.rating);
      if ($.fn.rating) {
        $detailRating.rating('update', parseFloat(product.rating));
      }
    }

    function applyVolumePrice(vol) {
      var pricing = product.volumes[vol] || { sale: product.salePrice, orig: product.origPrice };
      $('#detailSalePrice').text(formatVND(pricing.sale));
      $('#detailOrigPrice').text(formatVND(pricing.orig));
      $('#detailDiscountBadge').text(product.discount);
    }

    // Populate variants dropdown
    var $select = $('#productVariantSelect').empty();
    $.each(product.variants, function (idx, val) {
      $select.append($('<option></option>').val(val).text(val));
    });

    // Populate main image (xzoom + xoriginal) & thumbnails (xzoom-gallery)
    var firstImg = product.images[0];
    $('#mainProductImg').attr({
      src: firstImg,
      xoriginal: toHdPath(firstImg),
      alt: product.name
    });

    var $thumbContainer = $('#productThumbnails').empty();
    $.each(product.images, function (idx, imgSrc) {
      var hdSrc = toHdPath(imgSrc);
      var $link = $(
        '<a href="' + hdSrc + '">' +
          '<img class="xzoom-gallery" width="80" src="' + imgSrc + '" xpreview="' + imgSrc + '" alt="' + product.name + ' - ảnh ' + (idx + 1) + '">' +
        '</a>'
      );
      $thumbContainer.append($link);
    });

    // Initialize payalord/xZoom plugin on main image & gallery thumbnails
    if ($.fn.xzoom) {
      var isMobile = $(window).width() < 768;
      $('.xzoom, .xzoom-gallery').xzoom({
        zoomWidth: 420,
        zoomHeight: 420,
        title: false,
        tint: '#2c2124',
        tintOpacity: 0.2,
        Xoffset: 18,
        smoothZoomMove: 4,
        smoothLensMove: 2,
        smoothScale: 6,
        defaultScale: 0,
        scroll: true,
        position: isMobile ? 'lens' : 'right',
        lensShape: 'box'
      });
    }

    // Default active volume
    applyVolumePrice('30ml');

    // Volume button group handler
    $('#volumeBtnGroup .btn').on('click', function () {
      $('#volumeBtnGroup .btn').removeClass('active');
      $(this).addClass('active');
      var vol = $(this).data('volume');
      $('#selectedVolumeInput').val(vol);
      applyVolumePrice(vol);
    });

    // Add to Cart handler
    $('#addToCartForm').on('submit', function (e) {
      e.preventDefault();
      var qty = parseInt($('#productQty').val(), 10) || 1;
      var variant = $('#productVariantSelect').val();
      var vol = $('#volumeBtnGroup .btn.active').data('volume') || '30ml';
      incrementCart(qty);
      showToast(
        'Đã thêm <strong>' + qty + ' x ' + product.name + ' (' + vol + ')</strong> vào giỏ hàng!<br>' +
        '<small>' + variant + '</small> — <a href="ecommerce-status.html"><strong>Xem đơn hàng &raquo;</strong></a>',
        'success'
      );
    });

    // Contact Seller modal
    $('#contactSellerProduct').text(product.name);
    $('#contactSellerForm').on('submit', function (e) {
      e.preventDefault();
      var msg = $.trim($('#sellerMsgText').val());
      if (!msg) return;
      $('#contactSellerModal').modal('hide');
      $('#sellerMsgText').val('');
      showToast('Tin nhắn của bạn đã được gửi đến chuyên viên tư vấn GlowUp Cosmetics!', 'info');
    });

    // Submit Review (uses kartik-v/bootstrap-star-rating)
    $('#leaveReviewForm').on('submit', function (e) {
      e.preventDefault();
      var reviewer = $.trim($('#reviewerName').val()) || 'Khách hàng GlowUp';
      var comment = $.trim($('#reviewComment').val());
      var selectedStars = parseFloat($('#reviewRatingValue').val()) || 5;
      if (!comment) {
        showToast('Vui lòng nhập nội dung đánh giá của bạn.', 'warning');
        return;
      }

      var initial = reviewer.charAt(0).toUpperCase();
      var vol = $('#volumeBtnGroup .btn.active').data('volume') || '30ml';
      var $newReview = $(
        '<div class="review-item" style="display:none;">' +
          '<div class="media">' +
            '<div class="media-left"><span class="review-avatar">' + $('<div>').text(initial).html() + '</span></div>' +
            '<div class="media-body">' +
              '<div class="clearfix">' +
                '<strong class="pull-left">' + $('<div>').text(reviewer).html() + '</strong>' +
                '<span class="text-muted pull-right small">Vừa xong</span>' +
              '</div>' +
              '<div class="rating-inline-row" style="margin:4px 0 6px;">' +
                '<input type="text" class="rating js-dynamic-rating" value="' + selectedStars + '" data-min="0" data-max="5" data-step="0.5" data-size="xs" data-show-clear="false" data-show-caption="false" data-readonly="true" readonly>' +
                '<span class="rating-count-text">Phân loại: ' + vol + ' • Đã mua hàng</span>' +
              '</div>' +
              '<p class="text-muted" style="margin-bottom:0;line-height:1.6;">' + $('<div>').text(comment).html() + '</p>' +
            '</div>' +
          '</div>' +
        '</div>'
      );

      $('#customerReviewsList').prepend($newReview);
      if ($.fn.rating) {
        $newReview.find('.js-dynamic-rating').rating({
          size: 'xs',
          showClear: false,
          showCaption: false,
          readonly: true
        });
      }
      $newReview.slideDown(260);
      $('#reviewerName').val('');
      $('#reviewComment').val('');
      if ($.fn.rating) {
        $('#reviewRatingValue').rating('update', 5);
      }
      showToast('Cảm ơn bạn đã gửi đánh giá ' + selectedStars + ' sao cho sản phẩm!', 'success');
    });
  }

  /* ---------- Order Status Page Logic ---------- */
  function initStatusPage() {
    if (!$('#orderStatusTable').length) return;

    // Filter orders by status
    $('#orderFilterGroup .btn').on('click', function () {
      $('#orderFilterGroup .btn').removeClass('active');
      $(this).addClass('active');
      var status = $(this).data('status');
      $('#orderStatusTable tbody tr').each(function () {
        if (status === 'all' || $(this).data('status') === status) {
          $(this).show();
        } else {
          $(this).hide();
        }
      });
    });

    // Status tracking modal
    $('.js-status-btn').on('click', function () {
      var orderCode = $(this).data('order');
      var product = $(this).data('product');
      var status = $(this).data('status');
      $('#trackOrderCode').text(orderCode);
      $('#trackOrderProduct').text(product);
      if (status === 'completed') {
        $('#trackProgressBar').css('width', '100%').removeClass('progress-bar-warning').addClass('progress-bar-success');
        $('#trackStatusDesc').html('<span class="label label-success">Completed</span> Đơn hàng đã được giao thành công và xác nhận bởi khách hàng.');
      } else {
        $('#trackProgressBar').css('width', '65%').removeClass('progress-bar-success').addClass('progress-bar-warning');
        $('#trackStatusDesc').html('<span class="label label-warning">Shipping</span> Đơn hàng đang trên đường giao đến địa chỉ của bạn (dự kiến trong 1–2 ngày tới).');
      }
      $('#trackOrderModal').modal('show');
    });

    // Order message modal
    $('.js-order-msg').on('click', function (e) {
      e.preventDefault();
      var orderCode = $(this).data('order');
      var product = $(this).data('product');
      $('#chatOrderCode').text(orderCode);
      $('#chatOrderProduct').text(product);
      $('#orderChatHistory').html(
        '<div class="well well-sm" style="background:#fdf2f4;border-color:#f0dce0;margin-bottom:10px;">' +
          '<strong>GlowUp CSKH:</strong> <span class="text-muted small pull-right">09:15</span><br>' +
          'Xin chào! Cảm ơn bạn đã đặt mua <strong>' + product + '</strong> (' + orderCode + '). Bạn cần shop hỗ trợ thêm thông tin gì không ạ?' +
        '</div>'
      );
      $('#orderMessageModal').modal('show');
    });

    $('#orderChatForm').on('submit', function (e) {
      e.preventDefault();
      var text = $.trim($('#orderChatInput').val());
      if (!text) return;
      $('#orderChatHistory').append(
        '<div class="well well-sm text-right" style="background:#f6f7f9;border-color:#e4e7ec;margin-bottom:10px;">' +
          '<strong>Bạn:</strong> <span class="text-muted small pull-left">Vừa xong</span><br>' +
          $('<div>').text(text).html() +
        '</div>'
      );
      $('#orderChatInput').val('');
      showToast('Đã gửi tin nhắn tới GlowUp Cosmetics!', 'info');
    });
  }

  $(document).ready(function () {
    initCartBadge();
    initSignInModal();
    initGlobalSearch();
    initHomePage();
    initDetailPage();
    initStatusPage();
  });

})(jQuery);
