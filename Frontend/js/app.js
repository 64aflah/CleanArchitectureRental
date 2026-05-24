// Utility functions for the Rental Property Management System

// API Configuration
const API_BASE_URL = 'http://localhost:5000/api';

// Set JWT token in localStorage
function setToken(token) {
    localStorage.setItem('token', token);
}

// Get JWT token from localStorage
function getToken() {
    return localStorage.getItem('token');
}

// Set user in localStorage
function setUser(user) {
    localStorage.setItem('user', JSON.stringify(user));
}

// Get user from localStorage
function getUser() {
    const user = localStorage.getItem('user');
    return user ? JSON.parse(user) : null;
}

// Clear authentication data
function clearAuth() {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
}

// Fetch helper with JWT token
async function fetchWithAuth(endpoint, options = {}) {
    const token = getToken();
    const headers = {
        'Content-Type': 'application/json',
        ...options.headers
    };

    if (token) {
        headers.Authorization = `Bearer ${token}`;
    }

    const response = await fetch(`${API_BASE_URL}${endpoint}`, {
        ...options,
        headers
    });

    return response.json();
}

// Check if user is authenticated
function isAuthenticated() {
    return !!getToken();
}

// Get user role
function getUserRole() {
    const user = getUser();
    return user ? user.role : null;
}

// Check if user has specific role
function hasRole(role) {
    return getUserRole() === role;
}

// Format date
function formatDate(dateString) {
    return new Date(dateString).toLocaleDateString('en-US', {
        year: 'numeric',
        month: 'long',
        day: 'numeric'
    });
}

// Format currency
function formatCurrency(amount) {
    return new Intl.NumberFormat('en-US', {
        style: 'currency',
        currency: 'USD'
    }).format(amount);
}

// Logout user
function logout() {
    clearAuth();
    window.location.href = '/index.html';
}

// Redirect to login if not authenticated
function requireAuth() {
    if (!isAuthenticated()) {
        window.location.href = '/login.html';
    }
}

// Require specific role
function requireRole(role) {
    if (!isAuthenticated() || !hasRole(role)) {
        window.location.href = '/index.html';
    }
}

// Export functions for use in other files
window.API = {
    fetchWithAuth,
    isAuthenticated,
    getUserRole,
    hasRole,
    setToken,
    getToken,
    setUser,
    getUser,
    clearAuth,
    requireAuth,
    requireRole,
    logout,
    formatDate,
    formatCurrency
};
