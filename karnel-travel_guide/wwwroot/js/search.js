// Filter tabs functionality
const filterTabs = document.querySelectorAll('.filter-tab');

filterTabs.forEach(tab => {
    tab.addEventListener('click', function () {
        filterTabs.forEach(t => t.classList.remove('active'));
        this.classList.add('active');
    });
});

// Search input functionality
const searchInput = document.querySelector('.search-input');
const searchBtn = document.querySelector('.search-btn');

searchBtn.addEventListener('click', function () {
    const searchValue = searchInput.value.trim();
    if (searchValue) {
        console.log('Searching for:', searchValue);
        alert('Searching for: ' + searchValue);
    }
});

// Enter key search
searchInput.addEventListener('keypress', function (e) {
    if (e.key === 'Enter') {
        searchBtn.click();
    }
});

// Popular search tags
const searchTags = document.querySelectorAll('.search-tag');

searchTags.forEach(tag => {
    tag.addEventListener('click', function (e) {
        e.preventDefault();
        searchInput.value = this.textContent;
        searchInput.focus();
    });
});



