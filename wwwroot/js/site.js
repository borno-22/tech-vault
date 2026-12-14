// TechVault Storefront Interactions (Gizmos Light & Dark System)

function previewProductImage(input) {
    const preview = document.getElementById('productImagePreview');
    if (!preview || !input.files || !input.files[0]) {
        return;
    }

    const reader = new FileReader();
    reader.onload = function (e) {
        preview.src = e.target.result;
    };
    reader.readAsDataURL(input.files[0]);
}

function copyPromoCode(code, el) {
    if (!navigator.clipboard) return;
    navigator.clipboard.writeText(code).then(function () {
        const orig = el.innerHTML;
        el.innerHTML = '<i class="bi bi-check2"></i> Copied ' + code;
        setTimeout(function () {
            el.innerHTML = orig;
        }, 1600);
    });
}

function stepQtyInput(btn, delta) {
    const wrapper = btn.closest('.tv-qty-stepper');
    if (!wrapper) return;
    const input = wrapper.querySelector('input[type="number"]');
    if (!input || input.disabled) return;
    const min = parseInt(input.min || '1', 10);
    const max = parseInt(input.max || '99', 10);
    const cur = parseInt(input.value || '1', 10);
    const next = Math.max(min, Math.min(max, cur + delta));
    input.value = next;
}

document.addEventListener('DOMContentLoaded', function () {
    // 1. Sticky Header Elevation & Floating Scroll-to-Top
    const headerWrap = document.querySelector('.gz-header-wrap');
    const scrollTopBtn = document.getElementById('gzScrollTopBtn');

    const handleScroll = () => {
        const y = window.scrollY || 0;
        if (headerWrap) {
            headerWrap.classList.toggle('is-scrolled', y > 12);
        }
        if (scrollTopBtn) {
            scrollTopBtn.classList.toggle('is-visible', y > 320);
        }
    };

    window.addEventListener('scroll', handleScroll, { passive: true });
    handleScroll();

    if (scrollTopBtn) {
        scrollTopBtn.addEventListener('click', () => {
            window.scrollTo({ top: 0, behavior: 'smooth' });
        });
    }

    // 2. Smooth Scroll-Reveal
    const reveals = document.querySelectorAll('.tv-reveal');
    if (reveals.length > 0 && 'IntersectionObserver' in window) {
        const io = new IntersectionObserver((entries) => {
            entries.forEach((entry) => {
                if (entry.isIntersecting) {
                    entry.target.classList.add('is-visible');
                    io.unobserve(entry.target);
                }
            });
        }, { threshold: 0.05, rootMargin: '0px 0px -20px 0px' });

        reveals.forEach((el, idx) => {
            el.style.transitionDelay = Math.min(idx * 30, 160) + 'ms';
            io.observe(el);
        });
    } else {
        reveals.forEach((el) => el.classList.add('is-visible'));
    }

    // 3. Hero Carousel Controller
    document.querySelectorAll('[data-tv-carousel]').forEach((carousel) => {
        const slides = Array.from(carousel.querySelectorAll('[data-tv-slide]'));
        if (slides.length <= 1) return;

        let index = 0;
        const counterEl = carousel.querySelector('[data-tv-counter]');
        const prevBtn = carousel.querySelector('[data-tv-prev]');
        const nextBtn = carousel.querySelector('[data-tv-next]');
        const dots = Array.from(carousel.querySelectorAll('[data-tv-dot]'));

        function show(idx) {
            index = (idx + slides.length) % slides.length;
            slides.forEach((s, i) => s.classList.toggle('is-active', i === index));
            dots.forEach((d, i) => d.classList.toggle('is-active', i === index));
            if (counterEl) {
                counterEl.textContent = String(index + 1).padStart(2, '0') + ' / ' + String(slides.length).padStart(2, '0');
            }
        }

        if (prevBtn) prevBtn.addEventListener('click', () => show(index - 1));
        if (nextBtn) nextBtn.addEventListener('click', () => show(index + 1));
        dots.forEach((dot, i) => dot.addEventListener('click', () => show(i)));

        let timer = setInterval(() => show(index + 1), 6000);
        carousel.addEventListener('mouseenter', () => clearInterval(timer));
        carousel.addEventListener('mouseleave', () => {
            clearInterval(timer);
            timer = setInterval(() => show(index + 1), 6000);
        });
    });

    // 4. Gizmos Tabbed Sections (Trending Products & Product Single Tabs)
    document.querySelectorAll('[data-gz-tabs]').forEach((tabGroup) => {
        const buttons = Array.from(tabGroup.querySelectorAll('[data-gz-tab]'));
        const panes = Array.from(tabGroup.querySelectorAll('[data-gz-pane]'));

        buttons.forEach((btn) => {
            btn.addEventListener('click', () => {
                const target = btn.getAttribute('data-gz-tab');
                buttons.forEach((b) => b.classList.toggle('is-active', b === btn));
                panes.forEach((p) => {
                    p.classList.toggle('is-active', p.getAttribute('data-gz-pane') === target);
                });
            });
        });
    });

    // 5. Header Category Select + Password Visibility Toggles
    document.querySelectorAll('[data-gz-toggle-pw]').forEach((btn) => {
        btn.addEventListener('click', () => {
            const targetId = btn.getAttribute('data-gz-toggle-pw');
            const input = document.getElementById(targetId);
            if (!input) return;
            const isHidden = input.type === 'password';
            input.type = isHidden ? 'text' : 'password';
            const icon = btn.querySelector('i');
            if (icon) {
                icon.className = isHidden ? 'bi bi-eye-slash' : 'bi bi-eye';
            }
        });
    });

    // 6. Footer Newsletter Feedback (UI-only graceful confirmation)
    const nlForm = document.getElementById('gzNewsletterForm');
    if (nlForm) {
        nlForm.addEventListener('submit', function (e) {
            e.preventDefault();
            const input = nlForm.querySelector('input[type="email"]');
            const feedback = document.getElementById('gzNewsletterFeedback');
            if (input && input.value.trim()) {
                if (feedback) {
                    feedback.classList.remove('d-none');
                    feedback.textContent = 'Subscribed ' + input.value.trim() + ' to TechVault alerts.';
                }
                input.value = '';
            }
        });
    }
});
