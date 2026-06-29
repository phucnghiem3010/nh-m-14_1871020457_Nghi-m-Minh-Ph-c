// ===== GYM Management - Premium Site JS =====

document.addEventListener('DOMContentLoaded', function () {

    // ===== Toast Auto-Dismiss =====
    const toasts = document.querySelectorAll('.toast.show');
    toasts.forEach(toastEl => {
        setTimeout(() => {
            const bsToast = bootstrap.Toast.getOrCreateInstance(toastEl);
            bsToast.hide();
        }, 4000);
    });

    // ===== Sidebar Toggle =====
    const sidebarToggle = document.getElementById('sidebarToggle');
    const sidebar = document.getElementById('sidebar');
    const content = document.getElementById('content');
    const overlay = document.getElementById('sidebarOverlay');

    if (sidebarToggle && sidebar) {
        sidebarToggle.addEventListener('click', function () {
            if (window.innerWidth <= 768) {
                sidebar.classList.toggle('show');
                overlay?.classList.toggle('active');
            } else {
                sidebar.classList.toggle('collapsed');
                if (content) content.classList.toggle('expanded');
            }
        });

        // Close sidebar on overlay click (mobile)
        overlay?.addEventListener('click', function () {
            sidebar.classList.remove('show');
            overlay.classList.remove('active');
        });

        document.addEventListener('click', function (e) {
            if (window.innerWidth <= 768 &&
                sidebar.classList.contains('show') &&
                !sidebar.contains(e.target) &&
                e.target !== sidebarToggle &&
                !sidebarToggle.contains(e.target)) {
                sidebar.classList.remove('show');
                overlay?.classList.remove('active');
            }
        });
    }

    // ===== Premium Delete Confirmation Modal =====
    initDeleteModal();

    // ===== Image Preview =====
    document.querySelectorAll('input[type="file"][data-preview]').forEach(input => {
        input.addEventListener('change', function () {
            const previewId = this.getAttribute('data-preview');
            const preview = document.getElementById(previewId);
            if (preview && this.files && this.files[0]) {
                const reader = new FileReader();
                reader.onload = e => {
                    preview.src = e.target.result;
                    preview.style.display = 'block';
                };
                reader.readAsDataURL(this.files[0]);
            }
        });
    });

    // ===== Currency Formatting =====
    document.querySelectorAll('.currency-input').forEach(input => {
        input.addEventListener('blur', function () {
            const val = parseFloat(this.value.replace(/,/g, ''));
            if (!isNaN(val)) this.value = val;
        });
    });

    // ===== Scroll Reveal Animation =====
    initScrollReveal();

    // ===== Landing Page Navbar Scroll =====
    initLandingNavbar();

    // ===== Smooth Scroll =====
    initSmoothScroll();

    // ===== Number Counter Animation =====
    initCounterAnimation();

    // ===== Particle Background =====
    initParticles();

    // ===== Stagger animation for cards =====
    initStaggerAnimation();

    // ===== Ripple Effect for Buttons =====
    initRippleEffect();

    // ===== Typed Text Effect =====
    initTypedEffect();

    // ===== Table Row Click Highlight =====
    initTableInteraction();

    // ===== Add title tooltips to action buttons =====
    initActionTooltips();
});

// ===== Premium Delete Modal =====
function initDeleteModal() {
    // Create modal HTML if not exists
    if (!document.getElementById('deleteModalOverlay')) {
        const modalHtml = `
        <div class="delete-modal-overlay" id="deleteModalOverlay">
            <div class="delete-modal">
                <div class="delete-modal-icon">
                    <i class="bi bi-exclamation-triangle-fill"></i>
                </div>
                <h5>Xác nhận xóa</h5>
                <p>Bạn có chắc chắn muốn xóa? Hành động này không thể hoàn tác.</p>
                <div class="delete-modal-actions">
                    <button class="btn btn-outline-secondary" id="deleteModalCancel">
                        <i class="bi bi-x-lg me-1"></i>Hủy
                    </button>
                    <button class="btn btn-danger" id="deleteModalConfirm">
                        <i class="bi bi-trash me-1"></i>Xóa
                    </button>
                </div>
            </div>
        </div>`;
        document.body.insertAdjacentHTML('beforeend', modalHtml);
    }

    const overlay = document.getElementById('deleteModalOverlay');
    const cancelBtn = document.getElementById('deleteModalCancel');
    const confirmBtn = document.getElementById('deleteModalConfirm');
    let pendingFormId = null;

    document.querySelectorAll('[data-delete-form]').forEach(btn => {
        btn.addEventListener('click', function (e) {
            e.preventDefault();
            pendingFormId = this.getAttribute('data-delete-form');
            overlay.classList.add('active');
        });
    });

    cancelBtn?.addEventListener('click', () => {
        overlay.classList.remove('active');
        pendingFormId = null;
    });

    confirmBtn?.addEventListener('click', () => {
        if (pendingFormId) {
            document.getElementById(pendingFormId)?.submit();
        }
        overlay.classList.remove('active');
    });

    // Close on overlay click
    overlay?.addEventListener('click', (e) => {
        if (e.target === overlay) {
            overlay.classList.remove('active');
            pendingFormId = null;
        }
    });

    // Close on Escape key
    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape' && overlay?.classList.contains('active')) {
            overlay.classList.remove('active');
            pendingFormId = null;
        }
    });
}

// ===== Scroll Reveal =====
function initScrollReveal() {
    const revealElements = document.querySelectorAll('.reveal, .reveal-left, .reveal-right');
    if (!revealElements.length) return;

    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('visible');
            }
        });
    }, {
        threshold: 0.1,
        rootMargin: '0px 0px -50px 0px'
    });

    revealElements.forEach(el => observer.observe(el));
}

// ===== Landing Navbar Scroll Effect =====
function initLandingNavbar() {
    const navbar = document.querySelector('.landing-navbar');
    if (!navbar) return;

    window.addEventListener('scroll', () => {
        if (window.scrollY > 50) {
            navbar.classList.add('scrolled');
        } else {
            navbar.classList.remove('scrolled');
        }
    });
}

// ===== Smooth Scroll =====
function initSmoothScroll() {
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            const targetId = this.getAttribute('href');
            if (targetId === '#') return;

            const target = document.querySelector(targetId);
            if (target) {
                e.preventDefault();
                target.scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });
            }
        });
    });
}

// ===== Counter Animation =====
function initCounterAnimation() {
    const counters = document.querySelectorAll('[data-count]');
    if (!counters.length) return;

    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const el = entry.target;
                const target = parseInt(el.getAttribute('data-count'));
                const suffix = el.getAttribute('data-suffix') || '';
                const prefix = el.getAttribute('data-prefix') || '';
                const duration = 2000;
                const startTime = performance.now();

                function updateCounter(currentTime) {
                    const elapsed = currentTime - startTime;
                    const progress = Math.min(elapsed / duration, 1);

                    // Ease out cubic
                    const eased = 1 - Math.pow(1 - progress, 3);
                    const current = Math.round(target * eased);

                    el.textContent = prefix + current.toLocaleString('vi-VN') + suffix;

                    if (progress < 1) {
                        requestAnimationFrame(updateCounter);
                    }
                }

                requestAnimationFrame(updateCounter);
                observer.unobserve(el);
            }
        });
    }, { threshold: 0.5 });

    counters.forEach(el => observer.observe(el));
}

// ===== Particle Background =====
function initParticles() {
    const canvas = document.getElementById('particles-canvas');
    if (!canvas) return;

    const ctx = canvas.getContext('2d');
    let particles = [];
    let animationId;

    function resize() {
        canvas.width = canvas.parentElement.offsetWidth;
        canvas.height = canvas.parentElement.offsetHeight;
    }

    resize();
    window.addEventListener('resize', resize);

    class Particle {
        constructor() {
            this.reset();
        }

        reset() {
            this.x = Math.random() * canvas.width;
            this.y = Math.random() * canvas.height;
            this.size = Math.random() * 2 + 0.5;
            this.speedX = (Math.random() - 0.5) * 0.5;
            this.speedY = (Math.random() - 0.5) * 0.5;
            this.opacity = Math.random() * 0.5 + 0.1;
            this.hue = Math.random() > 0.5 ? 268 : 160; // Purple or green
        }

        update() {
            this.x += this.speedX;
            this.y += this.speedY;

            if (this.x < 0 || this.x > canvas.width) this.speedX *= -1;
            if (this.y < 0 || this.y > canvas.height) this.speedY *= -1;
        }

        draw() {
            ctx.beginPath();
            ctx.arc(this.x, this.y, this.size, 0, Math.PI * 2);
            ctx.fillStyle = `hsla(${this.hue}, 80%, 65%, ${this.opacity})`;
            ctx.fill();
        }
    }

    // Create particles
    const particleCount = Math.min(80, Math.floor(canvas.width * canvas.height / 15000));
    for (let i = 0; i < particleCount; i++) {
        particles.push(new Particle());
    }

    function connectParticles() {
        for (let i = 0; i < particles.length; i++) {
            for (let j = i + 1; j < particles.length; j++) {
                const dx = particles[i].x - particles[j].x;
                const dy = particles[i].y - particles[j].y;
                const dist = Math.sqrt(dx * dx + dy * dy);

                if (dist < 120) {
                    ctx.beginPath();
                    ctx.strokeStyle = `rgba(124, 58, 237, ${0.08 * (1 - dist / 120)})`;
                    ctx.lineWidth = 0.5;
                    ctx.moveTo(particles[i].x, particles[i].y);
                    ctx.lineTo(particles[j].x, particles[j].y);
                    ctx.stroke();
                }
            }
        }
    }

    function animate() {
        ctx.clearRect(0, 0, canvas.width, canvas.height);

        particles.forEach(p => {
            p.update();
            p.draw();
        });

        connectParticles();
        animationId = requestAnimationFrame(animate);
    }

    animate();
}

// ===== Stagger Animation for Cards =====
function initStaggerAnimation() {
    const cards = document.querySelectorAll('.stagger-item');
    if (!cards.length) return;

    const observer = new IntersectionObserver((entries) => {
        entries.forEach((entry, index) => {
            if (entry.isIntersecting) {
                setTimeout(() => {
                    entry.target.classList.add('visible');
                }, index * 100);
                observer.unobserve(entry.target);
            }
        });
    }, { threshold: 0.1 });

    cards.forEach(card => observer.observe(card));
}

// ===== Ripple Effect =====
function initRippleEffect() {
    document.querySelectorAll('.btn-hero-primary, .btn-pricing-primary, .btn-cta, .btn-primary').forEach(btn => {
        btn.addEventListener('click', function (e) {
            const ripple = document.createElement('span');
            const rect = this.getBoundingClientRect();
            const size = Math.max(rect.width, rect.height);

            ripple.style.cssText = `
                position: absolute;
                border-radius: 50%;
                background: rgba(255,255,255,0.3);
                width: ${size}px;
                height: ${size}px;
                left: ${e.clientX - rect.left - size / 2}px;
                top: ${e.clientY - rect.top - size / 2}px;
                transform: scale(0);
                animation: ripple-effect 0.6s ease-out;
                pointer-events: none;
            `;

            this.style.position = 'relative';
            this.style.overflow = 'hidden';
            this.appendChild(ripple);

            setTimeout(() => ripple.remove(), 600);
        });
    });

    // Add ripple keyframes
    if (!document.getElementById('ripple-styles')) {
        const style = document.createElement('style');
        style.id = 'ripple-styles';
        style.textContent = `
            @keyframes ripple-effect {
                to { transform: scale(4); opacity: 0; }
            }
        `;
        document.head.appendChild(style);
    }
}

// ===== Typed Effect for Hero =====
function initTypedEffect() {
    const typedEl = document.querySelector('.typed-text');
    if (!typedEl) return;

    const words = typedEl.dataset.words?.split('|') || ['Sức mạnh', 'Sức khỏe', 'Kỷ luật'];
    let wordIndex = 0;
    let charIndex = 0;
    let isDeleting = false;

    function type() {
        const currentWord = words[wordIndex];

        if (isDeleting) {
            typedEl.textContent = currentWord.substring(0, charIndex - 1);
            charIndex--;
        } else {
            typedEl.textContent = currentWord.substring(0, charIndex + 1);
            charIndex++;
        }

        let typeSpeed = isDeleting ? 50 : 100;

        if (!isDeleting && charIndex === currentWord.length) {
            typeSpeed = 2000; // Pause at end
            isDeleting = true;
        } else if (isDeleting && charIndex === 0) {
            isDeleting = false;
            wordIndex = (wordIndex + 1) % words.length;
            typeSpeed = 500;
        }

        setTimeout(type, typeSpeed);
    }

    type();
}

// ===== Table Interaction =====
function initTableInteraction() {
    document.querySelectorAll('.table-hover tbody tr').forEach(row => {
        // Add subtle animation on row appearance
        row.style.opacity = '0';
        row.style.transform = 'translateY(10px)';

        const observer = new IntersectionObserver(entries => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    const delay = Array.from(row.parentNode.children).indexOf(row) * 50;
                    setTimeout(() => {
                        row.style.transition = 'all 0.4s ease-out';
                        row.style.opacity = '1';
                        row.style.transform = 'translateY(0)';
                    }, delay);
                    observer.unobserve(row);
                }
            });
        }, { threshold: 0.1 });

        observer.observe(row);
    });
}

// ===== Action Button Tooltips =====
function initActionTooltips() {
    document.querySelectorAll('.btn-outline-primary.btn-action').forEach(btn => {
        if (!btn.title) btn.title = 'Sửa';
    });
    document.querySelectorAll('.btn-outline-danger.btn-action').forEach(btn => {
        if (!btn.title) btn.title = 'Xóa';
    });
    document.querySelectorAll('.btn-outline-info.btn-action').forEach(btn => {
        if (!btn.title) btn.title = 'Xem';
    });
}

// ===== Utility Functions =====
function sortTable(column, currentSort, currentDesc, baseUrl) {
    const newDesc = currentSort === column ? !currentDesc : false;
    const url = new URL(baseUrl, window.location.origin);
    const params = new URLSearchParams(window.location.search);
    params.set('sortBy', column);
    params.set('sortDesc', newDesc);
    params.set('page', '1');
    window.location.href = url.pathname + '?' + params.toString();
}

function formatVND(amount) {
    return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(amount);
}
