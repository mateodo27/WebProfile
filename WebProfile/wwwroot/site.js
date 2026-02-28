document.addEventListener('DOMContentLoaded', function () {

    window.addEventListener('load', function () {
        var preloader = document.getElementById('preloader');
        if (preloader) {
            preloader.classList.add('loaded');
            setTimeout(function () { preloader.style.display = 'none'; }, 600);
        }
    });

    var scrollElements = document.querySelectorAll('.scroll-animate');
    if (scrollElements.length > 0) {
        var observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    entry.target.classList.add('visible');
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.08, rootMargin: '0px 0px -40px 0px' });

        scrollElements.forEach(function (el) { observer.observe(el); });
    }

    var sections = document.querySelectorAll('section[id]');
    var navLinks = document.querySelectorAll('.nav-links a[href^="#"]');

    function updateActiveNav() {
        var scrollY = window.scrollY + 120;

        var active = null;
        sections.forEach(function (section) {
            var top = section.offsetTop;
            var height = section.offsetHeight;
            if (scrollY >= top && scrollY < top + height) {
                active = section.getAttribute('id');
            }
        });

        navLinks.forEach(function (link) {
            link.classList.remove('active');
            if (active && link.getAttribute('href') === '#' + active) {
                link.classList.add('active');
            }
        });
    }

    window.addEventListener('scroll', updateActiveNav);
    updateActiveNav();

    var backToTop = document.getElementById('back-to-top');
    if (backToTop) {
        window.addEventListener('scroll', function () {
            if (window.scrollY > 500) {
                backToTop.classList.add('visible');
            } else {
                backToTop.classList.remove('visible');
            }
        });

        backToTop.addEventListener('click', function () {
            window.scrollTo({ top: 0, behavior: 'smooth' });
        });
    }

    var typedElement = document.getElementById('typed-text');
    if (typedElement && typedElement.dataset.roles) {
        var roles = typedElement.dataset.roles.split(',');
        var roleIndex = 0;
        var charIndex = 0;
        var isDeleting = false;
        var speed = 100;

        function type() {
            var current = roles[roleIndex];

            if (isDeleting) {
                charIndex--;
                typedElement.textContent = current.substring(0, charIndex);
                speed = 40;
            } else {
                charIndex++;
                typedElement.textContent = current.substring(0, charIndex);
                speed = 90;
            }

            if (!isDeleting && charIndex === current.length) {
                speed = 2200;
                isDeleting = true;
            } else if (isDeleting && charIndex === 0) {
                isDeleting = false;
                roleIndex = (roleIndex + 1) % roles.length;
                speed = 400;
            }

            setTimeout(type, speed);
        }

        type();
    }

    var mobileNav = document.getElementById('nav-links');
    if (mobileNav) {
        mobileNav.querySelectorAll('a').forEach(function (link) {
            link.addEventListener('click', function () {
                closeMobileNav();
            });
        });
    }

    document.addEventListener('click', function (e) {
        var nav = document.getElementById('nav-links');
        var hamburger = document.getElementById('nav-hamburger');
        if (nav && nav.classList.contains('open') && !nav.contains(e.target) && !hamburger.contains(e.target)) {
            closeMobileNav();
        }
    });

    updateThemeIcon(document.documentElement.getAttribute('data-theme') || 'dark');
});

function toggleMobileNav() {
    var nav = document.getElementById('nav-links');
    var hamburger = document.getElementById('nav-hamburger');
    var isOpen = nav.classList.toggle('open');
    hamburger.classList.toggle('open', isOpen);
    document.body.classList.toggle('nav-open', isOpen);
}

function closeMobileNav() {
    var nav = document.getElementById('nav-links');
    var hamburger = document.getElementById('nav-hamburger');
    if (nav) nav.classList.remove('open');
    if (hamburger) hamburger.classList.remove('open');
    document.body.classList.remove('nav-open');
}

function toggleTheme() {
    var html = document.documentElement;
    var current = html.getAttribute('data-theme') || 'dark';
    var next = current === 'dark' ? 'light' : 'dark';
    html.setAttribute('data-theme', next);
    localStorage.setItem('theme', next);
    updateThemeIcon(next);
}

function updateThemeIcon(theme) {
    var icon = document.getElementById('theme-icon');
    if (icon) {
        icon.className = theme === 'dark' ? 'fa-solid fa-sun' : 'fa-solid fa-moon';
    }
}

function handleContactForm(e) {
    e.preventDefault();

    var name = document.getElementById('contact-name').value.trim();
    var email = document.getElementById('contact-email').value.trim();
    var subject = document.getElementById('contact-subject').value.trim();
    var message = document.getElementById('contact-message').value.trim();
    var website = document.getElementById('contact-website').value;

    if (!name || !email || !subject || !message) return false;

    var btn = document.querySelector('.btn-submit');
    btn.disabled = true;
    btn.innerHTML = '<i class="fa-solid fa-spinner fa-spin"></i> <span>Sending...</span>';

    fetch('/api/contact', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ name: name, email: email, subject: subject, message: message, website: website })
    })
    .then(function (res) {
        if (res.ok) {
            document.getElementById('contact-form').reset();
            showToast('Message sent successfully!');
        } else {
            showToast('Failed to send. Please try again.', true);
        }
    })
    .catch(function () {
        showToast('Failed to send. Please try again.', true);
    })
    .finally(function () {
        btn.disabled = false;
        btn.innerHTML = '<i class="fa-solid fa-paper-plane"></i> <span>Send Message</span>';
    });

    return false;
}

function showToast(message, isError) {
    var existing = document.getElementById('toast-notification');
    if (existing) existing.remove();

    var icon = isError ? 'fa-circle-exclamation' : 'fa-check-circle';
    var toast = document.createElement('div');
    toast.id = 'toast-notification';
    toast.className = 'toast-notification' + (isError ? ' toast-error' : '');
    toast.innerHTML = '<i class="fa-solid ' + icon + '"></i> ' + message;
    document.body.appendChild(toast);

    requestAnimationFrame(function () {
        toast.classList.add('visible');
    });

    setTimeout(function () {
        toast.classList.remove('visible');
        setTimeout(function () { toast.remove(); }, 400);
    }, 3500);
}
