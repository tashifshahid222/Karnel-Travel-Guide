// Update time display
        function updateTime() {
            const now = new Date();
            document.getElementById('lastUpdate').textContent = now.toLocaleTimeString();
        }

        // Update time on load
        updateTime();

        // Dark Mode Toggle
        const themeToggle = document.getElementById('themeToggle');

        // Check if dark mode was saved in localStorage
        const darkModeEnabled = localStorage.getItem('darkMode') === 'true';
        if (darkModeEnabled) {
            document.body.classList.add('dark-mode');
            themeToggle.innerHTML = '<i class="fas fa-moon"></i>';
        }

        themeToggle.addEventListener('click', function () {
            document.body.classList.toggle('dark-mode');
            const isDarkMode = document.body.classList.contains('dark-mode');
            localStorage.setItem('darkMode', isDarkMode);

            // Update icon
            if (isDarkMode) {
                themeToggle.innerHTML = '<i class="fas fa-moon"></i>';
            } else {
                themeToggle.innerHTML = '<i class="fas fa-sun"></i>';
            }
        });

        // Handle sidebar menu toggle
        document.querySelectorAll('.nav-item').forEach(item => {
            item.addEventListener('click', function () {
                document.querySelectorAll('.nav-item').forEach(i => {
                    i.classList.remove('active');
                });
                this.classList.add('active');

                const nextElement = this.nextElementSibling;
                if (nextElement && nextElement.classList.contains('nav-submenu')) {
                    nextElement.classList.toggle('show');
                    const toggle = this.querySelector('.nav-toggle');
                    if (toggle) {
                        toggle.textContent = nextElement.classList.contains('show') ? '▼' : '▶';
                    }
                }
            });
        });

        // Handle header icons
        document.querySelectorAll('.header-icon').forEach(icon => {
            icon.addEventListener('click', function () {
                if (this.id !== 'themeToggle') {
                    console.log('Icon clicked:', this.title);
                }
            });
        });
        // Mobile Sidebar Toggle
        const mobileMenuBtn = document.getElementById('mobileMenuBtn');
        const sidebar = document.querySelector('.sidebar');
        const sidebarClose = document.getElementById('sidebarClose');

        mobileMenuBtn.addEventListener('click', function () {
            sidebar.classList.add('show');
        });

        sidebarClose.addEventListener('click', function () {
            sidebar.classList.remove('show');
        });



