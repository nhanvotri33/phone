const API_BASE = '/api';

// Utility functions
const getToken = () => localStorage.getItem('token');
const setToken = (token) => localStorage.setItem('token', token);
const clearAuth = () => { localStorage.removeItem('token'); localStorage.removeItem('username'); localStorage.removeItem('role'); };

function showToast(message, type = 'success') {
    const container = document.getElementById('toast-container');
    if (!container) return;
    
    const toast = document.createElement('div');
    toast.className = `toast ${type}`;
    toast.innerHTML = `
        <div class="toast-icon">${type === 'success' ? '✓' : '⚠'}</div>
        <div class="toast-message">${message}</div>
    `;
    container.appendChild(toast);
    setTimeout(() => toast.remove(), 3500);
}

// Fetch Helper with Auth
async function fetchApi(url, options = {}) {
    const token = getToken();
    const headers = {
        'Content-Type': 'application/json',
        ...options.headers
    };
    
    if (token) {
        headers['Authorization'] = `Bearer ${token}`;
    }

    try {
        const response = await fetch(`${API_BASE}${url}`, { ...options, headers });
        if (response.status === 401) {
            clearAuth();
            window.location.href = '/login.html';
            return null;
        }
        
        const contentType = response.headers.get('content-type');
        let data;
        if (contentType && contentType.includes('application/json')) {
            data = await response.json();
        } else {
            data = await response.text();
        }

        if (!response.ok) {
            throw new Error(data.message || data || 'Có lỗi xảy ra');
        }
        return data;
    } catch (error) {
        showToast(error.message, 'error');
        throw error;
    }
}

// UI Helpers
function updateNav() {
    const authLinks = document.getElementById('auth-links');
    const userLinks = document.getElementById('user-links');
    
    if (getToken()) {
        if(authLinks) authLinks.style.display = 'none';
        if(userLinks) {
            userLinks.style.display = 'flex';
            
            // Generate links dynamically to manage Profile and Admin role
            const username = localStorage.getItem('username') || 'User';
            const role = localStorage.getItem('role') || 'User';
            
            let linksHtml = `
                <span id="username-display" style="color: var(--text-secondary); font-size: 0.9rem; margin-right: 10px;">Xin chào, ${username}</span>
                <a href="/profile.html" style="${window.location.pathname.includes('profile') ? 'color: var(--accent-hover)' : ''}">Hồ sơ</a>
                <a href="/cart.html" style="${window.location.pathname.includes('cart') ? 'color: var(--accent-hover)' : ''}">🛒 Giỏ hàng</a>
                <a href="/my-orders.html" style="${window.location.pathname.includes('my-orders') ? 'color: var(--accent-hover)' : ''}">Đơn hàng của tôi</a>
            `;
            
            if (role === 'Admin') {
                linksHtml += `<a href="/admin.html" style="${window.location.pathname.includes('admin') ? 'color: var(--accent-hover)' : ''}">Quản trị</a>`;
            }
            
            linksHtml += `<a href="#" onclick="logout()">Đăng xuất</a>`;
            userLinks.innerHTML = linksHtml;
        }
    } else {
        if(authLinks) authLinks.style.display = 'flex';
        if(userLinks) userLinks.style.display = 'none';
    }
}

function logout() {
    clearAuth();
    window.location.href = '/';
}

// Ensure toast container exists
document.addEventListener('DOMContentLoaded', () => {
    if (!document.getElementById('toast-container')) {
        const tc = document.createElement('div');
        tc.id = 'toast-container';
        document.body.appendChild(tc);
    }
    updateNav();
});

// Cart Functions
async function addToCart(variantId) {
    try {
        await fetchApi('/CartItem', {
            method: 'POST',
            body: JSON.stringify({ variantId: variantId, quantity: 1 })
        });
        showToast('Đã thêm vào giỏ hàng');
    } catch (error) {
        console.error('Lỗi khi thêm giỏ hàng:', error);
    }
}
