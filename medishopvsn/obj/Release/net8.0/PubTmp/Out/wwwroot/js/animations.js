/**
 * Advanced Animation System for InnovaMedix Pharmaceuticals
 * Handles scroll animations, interactive effects, and dynamic animations
 */

class AnimationController {
    constructor() {
        this.init();
        this.setupScrollAnimations();
        this.setupIntersectionObserver();
        this.setupInteractiveAnimations();
        this.setupPageTransitions();
        this.setupLoadingAnimations();
    }

    init() {
        // Add animation classes to elements on page load
        this.addPageLoadAnimations();
        
        // Setup navbar scroll effects
        this.setupNavbarEffects();
        
        // Setup button click animations
        this.setupButtonAnimations();
        
        // Setup form animations
        this.setupFormAnimations();
        
        // Setup card hover effects
        this.setupCardAnimations();
        
        // Setup notification animations
        this.setupNotificationAnimations();
    }

    addPageLoadAnimations() {
        // Add staggered animations to elements
        const elements = document.querySelectorAll('.animate-on-load');
        elements.forEach((element, index) => {
            element.style.animationDelay = `${index * 0.1}s`;
            element.classList.add('animate-fadeInUp');
        });

        // Add hero section animation
        const hero = document.querySelector('.hero-section');
        if (hero) {
            hero.classList.add('animate-hero');
        }

        // Add card animations
        const cards = document.querySelectorAll('.card');
        cards.forEach((card, index) => {
            card.style.animationDelay = `${index * 0.2}s`;
            card.classList.add('animate-card');
        });

        // Add button animations
        const buttons = document.querySelectorAll('.btn');
        buttons.forEach((button, index) => {
            button.style.animationDelay = `${index * 0.1}s`;
            button.classList.add('animate-button');
        });
    }

    setupScrollAnimations() {
        // Throttle scroll events for better performance
        let ticking = false;
        
        window.addEventListener('scroll', () => {
            if (!ticking) {
                requestAnimationFrame(() => {
                    this.handleScroll();
                    ticking = false;
                });
                ticking = true;
            }
        });
    }

    handleScroll() {
        const scrollY = window.scrollY;
        const windowHeight = window.innerHeight;
        
        // Navbar scroll effect
        const navbar = document.querySelector('.navbar');
        if (navbar) {
            if (scrollY > 100) {
                navbar.classList.add('scrolled');
            } else {
                navbar.classList.remove('scrolled');
            }
        }

        // Parallax effects
        this.handleParallaxEffects(scrollY);
        
        // Progress bar animation
        this.animateProgressBars();
        
        // Counter animations
        this.animateCounters();
    }

    handleParallaxEffects(scrollY) {
        const parallaxElements = document.querySelectorAll('.parallax');
        parallaxElements.forEach(element => {
            const speed = element.dataset.speed || 0.5;
            const yPos = -(scrollY * speed);
            element.style.transform = `translateY(${yPos}px)`;
        });
    }

    setupIntersectionObserver() {
        const observerOptions = {
            threshold: 0.1,
            rootMargin: '0px 0px -50px 0px'
        };

        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    this.animateElement(entry.target);
                }
            });
        }, observerOptions);

        // Observe elements for scroll animations
        const scrollElements = document.querySelectorAll('.scroll-animate');
        scrollElements.forEach(element => {
            observer.observe(element);
        });

        // Observe counters
        const counters = document.querySelectorAll('.counter');
        counters.forEach(counter => {
            observer.observe(counter);
        });

        // Observe progress bars
        const progressBars = document.querySelectorAll('.progress-bar');
        progressBars.forEach(progressBar => {
            observer.observe(progressBar);
        });
    }

    animateElement(element) {
        const animationType = element.dataset.animation || 'fadeInUp';
        element.classList.add('animate', `animate-${animationType}`);
    }

    animateProgressBars() {
        const progressBars = document.querySelectorAll('.progress-bar');
        progressBars.forEach(bar => {
            const rect = bar.getBoundingClientRect();
            const isVisible = rect.top < window.innerHeight && rect.bottom > 0;
            
            if (isVisible && !bar.classList.contains('animated')) {
                const width = bar.dataset.width || '100%';
                bar.style.width = width;
                bar.classList.add('animated');
            }
        });
    }

    animateCounters() {
        const counters = document.querySelectorAll('.counter');
        counters.forEach(counter => {
            const rect = counter.getBoundingClientRect();
            const isVisible = rect.top < window.innerHeight && rect.bottom > 0;
            
            if (isVisible && !counter.classList.contains('animated')) {
                this.animateCounter(counter);
                counter.classList.add('animated');
            }
        });
    }

    animateCounter(element) {
        const target = parseInt(element.dataset.target);
        const duration = parseInt(element.dataset.duration) || 2000;
        const start = performance.now();
        
        const updateCounter = (currentTime) => {
            const elapsed = currentTime - start;
            const progress = Math.min(elapsed / duration, 1);
            const current = Math.floor(progress * target);
            
            element.textContent = current.toLocaleString();
            
            if (progress < 1) {
                requestAnimationFrame(updateCounter);
            }
        };
        
        requestAnimationFrame(updateCounter);
    }

    setupInteractiveAnimations() {
        // Button click animations
        document.addEventListener('click', (e) => {
            if (this.hasClass(e.target, 'btn') || this.hasClass(e.target, 'btn-enhanced')) {
                this.animateButtonClick(e.target);
            }
        });

        // Card hover animations
        document.addEventListener('mouseenter', (e) => {
            if (this.hasClass(e.target, 'card') || this.hasClass(e.target, 'card-enhanced')) {
                this.animateCardHover(e.target);
            }
        }, true);

        // Form focus animations
        document.addEventListener('focus', (e) => {
            if (this.hasClass(e.target, 'form-control') || this.hasClass(e.target, 'form-control-enhanced')) {
                this.animateFormFocus(e.target);
            }
        }, true);

        // Link hover animations
        document.addEventListener('mouseenter', (e) => {
            if (e.target.tagName === 'A') {
                this.animateLinkHover(e.target);
            }
        }, true);
    }

    animateButtonClick(button) {
        button.classList.add('click-bounce');
        setTimeout(() => {
            button.classList.remove('click-bounce');
        }, 300);
    }

    animateCardHover(card) {
        card.classList.add('hover-lift');
    }

    animateFormFocus(input) {
        const formGroup = input.closest('.form-group, .form-group-enhanced');
        if (formGroup) {
            formGroup.classList.add('focused');
        }
    }

    animateLinkHover(link) {
        link.classList.add('hover-bounce');
    }

    setupNavbarEffects() {
        const navbar = document.querySelector('.navbar');
        if (!navbar) return;

        // Add scroll effect class
        navbar.classList.add('navbar-enhanced');

        // Mobile menu animations
        const mobileToggle = document.querySelector('.navbar-toggler');
        const mobileMenu = document.querySelector('.navbar-collapse');
        
        if (mobileToggle && mobileMenu) {
            mobileToggle.addEventListener('click', () => {
                mobileMenu.classList.toggle('show');
                mobileToggle.classList.toggle('active');
            });
        }
    }

    setupButtonAnimations() {
        const buttons = document.querySelectorAll('.btn');
        buttons.forEach(button => {
            button.classList.add('btn-enhanced');
            
            // Add ripple effect
            button.addEventListener('click', (e) => {
                this.createRippleEffect(e, button);
            });
        });
    }

    createRippleEffect(event, button) {
        const ripple = document.createElement('span');
        const rect = button.getBoundingClientRect();
        const size = Math.max(rect.width, rect.height);
        const x = event.clientX - rect.left - size / 2;
        const y = event.clientY - rect.top - size / 2;
        
        ripple.style.width = ripple.style.height = size + 'px';
        ripple.style.left = x + 'px';
        ripple.style.top = y + 'px';
        ripple.classList.add('ripple');
        
        button.appendChild(ripple);
        
        setTimeout(() => {
            ripple.remove();
        }, 600);
    }

    setupFormAnimations() {
        const inputs = document.querySelectorAll('.form-control');
        inputs.forEach(input => {
            input.classList.add('form-control-enhanced');
            
            // Add floating label effect
            const formGroup = input.closest('.form-group');
            if (formGroup) {
                formGroup.classList.add('form-group-enhanced');
            }
        });
    }

    setupCardAnimations() {
        const cards = document.querySelectorAll('.card');
        cards.forEach(card => {
            card.classList.add('card-enhanced');
        });
    }

    setupNotificationAnimations() {
        // Show notification with animation
        window.showNotification = (message, type = 'info') => {
            const notification = document.createElement('div');
            notification.className = `alert alert-${type} alert-enhanced animate-notification`;
            notification.textContent = message;
            
            document.body.appendChild(notification);
            
            // Auto remove after 5 seconds
            setTimeout(() => {
                notification.classList.add('animate-fadeOut');
                setTimeout(() => {
                    notification.remove();
                }, 300);
            }, 5000);
        };
    }

    setupPageTransitions() {
        // Add page transition effects
        document.addEventListener('DOMContentLoaded', () => {
            document.body.classList.add('page-loaded');
        });

        // Handle form submissions with loading animation
        const forms = document.querySelectorAll('form');
        forms.forEach(form => {
            form.addEventListener('submit', () => {
                // Don't show loading overlay on SimpleQRScanner page
                if (!window.location.pathname.includes('SimpleQRScanner')) {
                    this.showLoadingOverlay();
                }
            });
        });
    }

    setupLoadingAnimations() {
        // Create loading overlay
        this.createLoadingOverlay();
        
        // Show loading on page load
        window.addEventListener('load', () => {
            this.hideLoadingOverlay();
        });
    }

    createLoadingOverlay() {
        const overlay = document.createElement('div');
        overlay.className = 'loading-overlay';
        overlay.innerHTML = `
            <div class="loading-content">
                <div class="spinner-enhanced"></div>
                <p class="mt-3">Loading...</p>
            </div>
        `;
        document.body.appendChild(overlay);
    }

    showLoadingOverlay() {
        const overlay = document.querySelector('.loading-overlay');
        if (overlay) {
            overlay.style.display = 'flex';
            overlay.classList.add('animate-fadeIn');
        }
    }

    hideLoadingOverlay() {
        const overlay = document.querySelector('.loading-overlay');
        if (overlay) {
            overlay.classList.add('animate-fadeOut');
            setTimeout(() => {
                overlay.style.display = 'none';
            }, 300);
        }
    }

    // Utility methods
    static addAnimationClass(element, animationClass, duration = 1000) {
        element.classList.add(animationClass);
        setTimeout(() => {
            element.classList.remove(animationClass);
        }, duration);
    }

    static staggerAnimation(elements, animationClass, delay = 100) {
        elements.forEach((element, index) => {
            setTimeout(() => {
                element.classList.add(animationClass);
            }, index * delay);
        });
    }

    static createParticleEffect(container, count = 50) {
        for (let i = 0; i < count; i++) {
            const particle = document.createElement('div');
            particle.className = 'particle';
            particle.style.left = Math.random() * 100 + '%';
            particle.style.animationDelay = Math.random() * 2 + 's';
            particle.style.animationDuration = (Math.random() * 3 + 2) + 's';
            container.appendChild(particle);
        }
    }

    // Helper method to check if element has a class (compatible with all browsers)
    hasClass(element, className) {
        if (!element || !element.classList) {
            return false;
        }
        return element.classList.contains(className);
    }
}

// Initialize animation controller when DOM is loaded
document.addEventListener('DOMContentLoaded', () => {
    new AnimationController();
});

// Add CSS for ripple effect
const rippleCSS = `
.ripple {
    position: absolute;
    border-radius: 50%;
    background: rgba(255, 255, 255, 0.6);
    transform: scale(0);
    animation: ripple-animation 0.6s linear;
    pointer-events: none;
}

@keyframes ripple-animation {
    to {
        transform: scale(4);
        opacity: 0;
    }
}

.particle {
    position: absolute;
    width: 4px;
    height: 4px;
    background: #007bff;
    border-radius: 50%;
    animation: particle-float linear infinite;
}

@keyframes particle-float {
    0% {
        transform: translateY(100vh) rotate(0deg);
        opacity: 1;
    }
    100% {
        transform: translateY(-100px) rotate(360deg);
        opacity: 0;
    }
}

.page-loaded {
    animation: pageLoad var(--animation-duration-slow) var(--animation-easing-smooth);
}

@keyframes pageLoad {
    from {
        opacity: 0;
        transform: translateY(20px);
    }
    to {
        opacity: 1;
        transform: translateY(0);
    }
}
`;

// Inject CSS
const style = document.createElement('style');
style.textContent = rippleCSS;
document.head.appendChild(style);

// Export for use in other scripts
window.AnimationController = AnimationController;
