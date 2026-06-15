// =============================================
// MobileVerse - Banner Slider & Interactions
// =============================================

(function () {
    'use strict';

    // ---- Banner Slider ----
    const track = document.getElementById('banner-track');
    const dots = document.querySelectorAll('.mv-dot');
    const prevBtn = document.getElementById('banner-prev');
    const nextBtn = document.getElementById('banner-next');
    const totalSlides = document.querySelectorAll('.mv-banner-slide').length;

    let currentSlide = 0;
    let autoSlideInterval = null;
    const AUTO_SLIDE_DELAY = 4500; // ms

    function goToSlide(index) {
        if (index < 0) index = totalSlides - 1;
        if (index >= totalSlides) index = 0;
        currentSlide = index;

        // Move track
        if (track) {
            track.style.transform = `translateX(-${currentSlide * (100 / totalSlides)}%)`;
        }

        // Update dots
        dots.forEach((dot, i) => {
            dot.classList.toggle('active', i === currentSlide);
        });
    }

    function nextSlide() {
        goToSlide(currentSlide + 1);
    }

    function prevSlide() {
        goToSlide(currentSlide - 1);
    }

    function startAutoSlide() {
        stopAutoSlide();
        autoSlideInterval = setInterval(nextSlide, AUTO_SLIDE_DELAY);
    }

    function stopAutoSlide() {
        if (autoSlideInterval) {
            clearInterval(autoSlideInterval);
            autoSlideInterval = null;
        }
    }

    // Event listeners
    if (nextBtn) {
        nextBtn.addEventListener('click', function () {
            nextSlide();
            startAutoSlide(); // Reset timer on manual interaction
        });
    }

    if (prevBtn) {
        prevBtn.addEventListener('click', function () {
            prevSlide();
            startAutoSlide();
        });
    }

    dots.forEach(function (dot) {
        dot.addEventListener('click', function () {
            const index = parseInt(this.getAttribute('data-index'), 10);
            goToSlide(index);
            startAutoSlide();
        });
    });

    // Pause auto-slide on hover
    const sliderEl = document.getElementById('banner-slider');
    if (sliderEl) {
        sliderEl.addEventListener('mouseenter', stopAutoSlide);
        sliderEl.addEventListener('mouseleave', startAutoSlide);
    }

    // Touch/swipe support for mobile
    let touchStartX = 0;
    let touchEndX = 0;

    if (sliderEl) {
        sliderEl.addEventListener('touchstart', function (e) {
            touchStartX = e.changedTouches[0].screenX;
        }, { passive: true });

        sliderEl.addEventListener('touchend', function (e) {
            touchEndX = e.changedTouches[0].screenX;
            const diff = touchStartX - touchEndX;
            if (Math.abs(diff) > 50) {
                if (diff > 0) {
                    nextSlide();
                } else {
                    prevSlide();
                }
                startAutoSlide();
            }
        }, { passive: true });
    }

    // Start auto-slide
    startAutoSlide();

    // ---- Navbar scroll shadow ----
    const navbar = document.getElementById('main-navbar');
    if (navbar) {
        window.addEventListener('scroll', function () {
            if (window.scrollY > 10) {
                navbar.style.boxShadow = '0 8px 30px rgba(255, 107, 53, 0.4)';
            } else {
                navbar.style.boxShadow = '0 4px 20px rgba(255, 107, 53, 0.35)';
            }
        }, { passive: true });
    }

    // ---- Search input focus animation + suggestions ----
    const searchInput = document.getElementById('search-input');
    const searchBar = document.getElementById('search-bar');
    const searchDropdown = document.getElementById('search-dropdown');
    const searchBtn = document.getElementById('search-btn');

    if (searchInput && searchBar) {
        searchInput.addEventListener('focus', function () {
            searchBar.style.transform = 'scale(1.02)';
            searchBar.style.transition = 'transform 0.3s ease';
        });
        searchInput.addEventListener('blur', function () {
            searchBar.style.transform = 'scale(1)';
        });
    }

    // ---- Search suggestions ----
    var _suggestTimer = null;
    var _suggestActive = -1; // index of focused suggestion

    function navigateToSearch(q) {
        if (q && q.trim().length > 0) {
            window.location.href = '/Product?q=' + encodeURIComponent(q.trim());
        }
    }

    function highlightText(text, query) {
        if (!query) return text;
        var idx = text.toLowerCase().indexOf(query.toLowerCase());
        if (idx < 0) return text;
        return text.substring(0, idx)
            + '<mark>' + text.substring(idx, idx + query.length) + '</mark>'
            + text.substring(idx + query.length);
    }

    function formatVND(amount) {
        return amount.toLocaleString('vi-VN') + '₫';
    }

    function showDropdownLoading() {
        if (!searchDropdown) return;
        searchDropdown.innerHTML = '<div class="mv-search-dd-loading">Đang tìm kiếm...</div>';
        searchDropdown.classList.add('visible');
    }

    function hideDropdown() {
        if (!searchDropdown) return;
        searchDropdown.classList.remove('visible');
        searchDropdown.innerHTML = '';
        _suggestActive = -1;
    }

    function renderSuggestions(items, query) {
        if (!searchDropdown) return;
        if (!items || items.length === 0) {
            searchDropdown.innerHTML =
                '<div class="mv-search-dd-header">Không tìm thấy sản phẩm phù hợp</div>';
            searchDropdown.classList.add('visible');
            return;
        }

        var html = '<div class="mv-search-dd-header">Gợi ý sản phẩm</div>';
        items.forEach(function (item, i) {
            var imgHtml = item.thumbnail
                ? '<img src="' + item.thumbnail + '" alt="" />'
                : '<i class="fas fa-mobile-screen-button"></i>';
            var priceHtml = item.minPrice > 0
                ? '<div class="mv-search-dd-price">Từ ' + formatVND(item.minPrice) + '</div>'
                : '';
            html += '<a href="/Product?q=' + encodeURIComponent(item.name) + '" class="mv-search-dd-item" data-index="' + i + '">'
                + '<div class="mv-search-dd-img">' + imgHtml + '</div>'
                + '<div class="mv-search-dd-info">'
                +   '<div class="mv-search-dd-name">' + highlightText(item.name, query) + '</div>'
                +   priceHtml
                + '</div>'
                + '<i class="fas fa-arrow-right" style="font-size:0.7rem;color:var(--mv-gray-400);flex-shrink:0"></i>'
                + '</a>';
        });
        html += '<a href="/Product?q=' + encodeURIComponent(query) + '" class="mv-search-dd-all">'
            + '<i class="fas fa-search"></i> Xem tất cả kết quả cho "<strong>' + query + '</strong>"'
            + '<i class="fas fa-chevron-right" style="margin-left:auto;font-size:0.7rem"></i>'
            + '</a>';

        searchDropdown.innerHTML = html;
        searchDropdown.classList.add('visible');
        _suggestActive = -1;
    }

    function fetchSuggestions(q) {
        showDropdownLoading();
        fetch('/Product/SearchSuggestions?q=' + encodeURIComponent(q))
            .then(function (r) { return r.json(); })
            .then(function (data) { renderSuggestions(data, q); })
            .catch(function () { hideDropdown(); });
    }

    if (searchInput) {
        searchInput.addEventListener('input', function () {
            clearTimeout(_suggestTimer);
            var val = this.value.trim();
            if (val.length < 2) { hideDropdown(); return; }
            _suggestTimer = setTimeout(function () { fetchSuggestions(val); }, 280);
        });

        searchInput.addEventListener('keydown', function (e) {
            var items = searchDropdown ? searchDropdown.querySelectorAll('.mv-search-dd-item') : [];
            var allLinks = searchDropdown ? searchDropdown.querySelectorAll('.mv-search-dd-item, .mv-search-dd-all') : [];

            if (e.key === 'ArrowDown') {
                e.preventDefault();
                _suggestActive = Math.min(_suggestActive + 1, allLinks.length - 1);
                allLinks.forEach(function (el, i) { el.classList.toggle('focused', i === _suggestActive); });
            } else if (e.key === 'ArrowUp') {
                e.preventDefault();
                _suggestActive = Math.max(_suggestActive - 1, -1);
                allLinks.forEach(function (el, i) { el.classList.toggle('focused', i === _suggestActive); });
            } else if (e.key === 'Enter') {
                e.preventDefault();
                if (_suggestActive >= 0 && allLinks[_suggestActive]) {
                    window.location.href = allLinks[_suggestActive].href;
                } else {
                    navigateToSearch(searchInput.value);
                }
            } else if (e.key === 'Escape') {
                hideDropdown();
                searchInput.blur();
            }
        });
    }

    if (searchBtn) {
        searchBtn.addEventListener('click', function () {
            navigateToSearch(searchInput ? searchInput.value : '');
        });
    }

    // Close dropdown when clicking outside
    document.addEventListener('click', function (e) {
        if (searchBar && !searchBar.contains(e.target)) {
            hideDropdown();
        }
    });

})();
