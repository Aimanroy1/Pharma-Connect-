/**
 * Products Page - Search, Sort & Filter Functionality
 * Enhanced user experience with real-time filtering
 */

document.addEventListener('DOMContentLoaded', function() {
    
    // Initialize variables
    let isotope;
    let searchTimeout;
    
    // Initialize Isotope layout
    function initIsotope() {
        const isotopeContainer = document.querySelector('.isotope-container');
        if (isotopeContainer) {
            isotope = new Isotope(isotopeContainer, {
                itemSelector: '.isotope-item',
                layoutMode: 'fitRows',
                filter: '*'
            });
        }
    }
    
    // Real-time search functionality
    function setupRealTimeSearch() {
        const searchInput = document.getElementById('search');
        const categorySelect = document.getElementById('categoryId');
        const sortSelect = document.getElementById('sortBy');
        
        if (searchInput) {
            searchInput.addEventListener('input', function() {
                clearTimeout(searchTimeout);
                searchTimeout = setTimeout(() => {
                    performRealTimeFilter();
                }, 300); // Debounce for 300ms
            });
        }
        
        if (categorySelect) {
            categorySelect.addEventListener('change', performRealTimeFilter);
        }
        
        if (sortSelect) {
            sortSelect.addEventListener('change', performRealTimeFilter);
        }
    }
    
    // Perform real-time filtering without page reload
    function performRealTimeFilter() {
        const searchTerm = document.getElementById('search').value.toLowerCase();
        const selectedCategory = document.getElementById('categoryId').value;
        const sortBy = document.getElementById('sortBy').value;
        
        // Get all product cards
        const productCards = document.querySelectorAll('.product-card');
        let visibleCount = 0;
        
        productCards.forEach(card => {
            const productName = card.dataset.name || '';
            const productDescription = card.dataset.description || '';
            const productCategory = card.dataset.category || '';
            
            // Check search criteria
            const matchesSearch = !searchTerm || 
                productName.includes(searchTerm) || 
                productDescription.includes(searchTerm);
            
            // Check category filter
            const matchesCategory = !selectedCategory || 
                productCategory === selectedCategory;
            
            // Show/hide based on criteria
            if (matchesSearch && matchesCategory) {
                card.style.display = 'block';
                visibleCount++;
            } else {
                card.style.display = 'none';
            }
        });
        
        // Update isotope layout
        if (isotope) {
            isotope.layout();
        }
        
        // Update results counter
        updateResultsCounter(visibleCount, searchTerm, selectedCategory);
        
        // Show/hide no results message
        toggleNoResultsMessage(visibleCount > 0);
        
        // Apply sorting
        applySorting(sortBy);
    }
    
    // Update results counter
    function updateResultsCounter(count, searchTerm, categoryId) {
        let existingAlert = document.querySelector('.search-results-alert');
        
        if (searchTerm || categoryId) {
            if (!existingAlert) {
                existingAlert = createResultsAlert();
            }
            
            let message = `Found <strong>${count}</strong> product(s)`;
            if (searchTerm) {
                message += ` matching "<strong>${searchTerm}</strong>"`;
            }
            if (categoryId) {
                const categorySelect = document.getElementById('categoryId');
                const categoryName = categorySelect.options[categorySelect.selectedIndex].text;
                if (categoryName !== 'All Categories') {
                    message += ` in category "<strong>${categoryName}</strong>"`;
                }
            }
            
            existingAlert.querySelector('span').innerHTML = message;
            existingAlert.style.display = 'block';
        } else if (existingAlert) {
            existingAlert.style.display = 'none';
        }
    }
    
    // Create results alert element
    function createResultsAlert() {
        const alertDiv = document.createElement('div');
        alertDiv.className = 'row mb-3 search-results-alert';
        alertDiv.innerHTML = `
            <div class="col-12">
                <div class="alert alert-info d-flex align-items-center">
                    <i class="bi bi-info-circle me-2"></i>
                    <span></span>
                </div>
            </div>
        `;
        
        const searchContainer = document.querySelector('.search-filter-container').parentNode.parentNode;
        searchContainer.insertAdjacentElement('afterend', alertDiv);
        return alertDiv;
    }
    
    // Toggle no results message
    function toggleNoResultsMessage(hasResults) {
        let noResultsDiv = document.querySelector('.no-results-dynamic');
        
        if (!hasResults) {
            if (!noResultsDiv) {
                noResultsDiv = document.createElement('div');
                noResultsDiv.className = 'row no-results-dynamic';
                noResultsDiv.innerHTML = `
                    <div class="col-12 text-center">
                        <div class="no-results p-5">
                            <i class="bi bi-search display-1 text-muted mb-3"></i>
                            <h4 class="text-muted">No products found</h4>
                            <p class="text-muted mb-4">Try adjusting your search criteria or browse all products.</p>
                            <button class="btn btn-primary" onclick="clearAllFilters()">
                                <i class="bi bi-grid me-2"></i>Clear Filters
                            </button>
                        </div>
                    </div>
                `;
                
                document.querySelector('.isotope-layout').insertAdjacentElement('afterend', noResultsDiv);
            }
            noResultsDiv.style.display = 'block';
        } else if (noResultsDiv) {
            noResultsDiv.style.display = 'none';
        }
    }
    
    // Apply sorting to visible products
    function applySorting(sortBy) {
        const container = document.querySelector('.isotope-container');
        const visibleCards = Array.from(container.querySelectorAll('.product-card[style*="block"], .product-card:not([style*="none"])'));
        
        visibleCards.sort((a, b) => {
            const aName = a.dataset.name || '';
            const bName = b.dataset.name || '';
            const aCategory = a.querySelector('.category-badge')?.textContent || '';
            const bCategory = b.querySelector('.category-badge')?.textContent || '';
            
            switch(sortBy) {
                case 'name_desc':
                    return bName.localeCompare(aName);
                case 'category':
                    return aCategory.localeCompare(bCategory);
                case 'category_desc':
                    return bCategory.localeCompare(aCategory);
                default: // 'name'
                    return aName.localeCompare(bName);
            }
        });
        
        // Reorder DOM elements
        visibleCards.forEach(card => {
            container.appendChild(card);
        });
        
        // Update isotope layout
        if (isotope) {
            isotope.reloadItems();
            isotope.layout();
        }
    }
    
    // Setup category filter buttons
    function setupCategoryFilters() {
        const filterButtons = document.querySelectorAll('.isotope-filters button');
        
        filterButtons.forEach(button => {
            button.addEventListener('click', function() {
                // Remove active class from all buttons
                filterButtons.forEach(btn => btn.classList.remove('filter-active', 'active'));
                
                // Add active class to clicked button
                this.classList.add('filter-active', 'active');
                
                // Get filter value
                const filterValue = this.getAttribute('data-filter');
                
                // Update category select to match
                if (filterValue === '*') {
                    document.getElementById('categoryId').value = '';
                } else {
                    const categoryId = filterValue.replace('.category-', '');
                    document.getElementById('categoryId').value = categoryId;
                }
                
                // Perform filtering
                performRealTimeFilter();
            });
        });
    }
    
    // Auto-submit form on changes
    function setupAutoSubmit() {
        const form = document.getElementById('productSearchForm');
        const autoSubmitElements = form.querySelectorAll('#categoryId, #sortBy');
        
        autoSubmitElements.forEach(element => {
            element.addEventListener('change', () => {
                // Update URL without page reload
                const formData = new FormData(form);
                const params = new URLSearchParams();
                
                for (let [key, value] of formData.entries()) {
                    if (value) params.append(key, value);
                }
                
                const newUrl = window.location.pathname + (params.toString() ? '?' + params.toString() : '');
                window.history.replaceState({}, '', newUrl);
            });
        });
    }
    
    // Clear all filters function (global)
    window.clearAllFilters = function() {
        document.getElementById('search').value = '';
        document.getElementById('categoryId').value = '';
        document.getElementById('sortBy').value = 'name';
        
        // Reset filter buttons
        document.querySelectorAll('.isotope-filters button').forEach(btn => {
            btn.classList.remove('filter-active', 'active');
        });
        document.querySelector('.isotope-filters button[data-filter="*"]').classList.add('filter-active', 'active');
        
        // Perform filtering
        performRealTimeFilter();
        
        // Update URL
        window.history.replaceState({}, '', window.location.pathname);
    };
    
    // Initialize everything
    function init() {
        // Small delay to ensure DOM is fully loaded
        setTimeout(() => {
            initIsotope();
            setupRealTimeSearch();
            setupCategoryFilters();
            setupAutoSubmit();
            
            // Initial filter if there are URL parameters
            const urlParams = new URLSearchParams(window.location.search);
            if (urlParams.has('search') || urlParams.has('categoryId')) {
                setTimeout(performRealTimeFilter, 100);
            }
        }, 100);
    }
    
    // Start initialization
    init();
    
    // Re-initialize on window resize
    window.addEventListener('resize', function() {
        if (isotope) {
            isotope.layout();
        }
    });
});

// Loading animation for search
function showSearchLoading() {
    const searchBtn = document.querySelector('button[type="submit"]');
    if (searchBtn) {
        searchBtn.innerHTML = '<i class="bi bi-hourglass-split"></i>';
        searchBtn.disabled = true;
        
        setTimeout(() => {
            searchBtn.innerHTML = '<i class="bi bi-search"></i>';
            searchBtn.disabled = false;
        }, 500);
    }
}
