// API Configuration
const API_CONFIG = {
  // Base URLs for different services
  AUTH_API_URL: process.env.REACT_APP_AUTH_API_URL || 'http://localhost:5216/api',
  PROJECT_API_URL: process.env.REACT_APP_PROJECT_API_URL || 'http://localhost:5011/api',
 
  // Request timeout
  TIMEOUT: 30000,
 
  // Retry configuration
  RETRY_ATTEMPTS: 3,
  RETRY_DELAY: 1000,
 
  // Token storage key
  TOKEN_KEY: 'walletAppToken',
 
  // API endpoints
  ENDPOINTS: {
    // Authentication endpoints
    AUTH: {
      LOGIN: '/auth/login',
      REGISTER: '/auth/register',
      REFRESH: '/auth/refresh',
      LOGOUT: '/auth/logout',
      PROFILE: '/auth/profile',
      CHANGE_PASSWORD: '/auth/change-password'
    },
   
    // Project management endpoints
    PROJECTS: {
      BASE: '/projects',
      SUMMARIES: '/projects/summaries',
      BY_ID: (id) => `/projects/${id}`
    },
   
    // Account management endpoints
    ACCOUNTS: {
      BASE: '/accounts',
      BY_ID: (id) => `/accounts/${id}`,
      CHANGE_OWNER: (id) => `/accounts/${id}/change-owner`,
      SUMMARY: (id) => `/accounts/${id}/summary`
    },
   
    // Transaction endpoints
    TRANSACTIONS: {
      BASE: '/transactions',
      DEPOSIT: '/transactions/deposit',
      TRANSFER: '/transactions/transfer',
      BY_ACCOUNT: (accountId) => `/transactions/account/${accountId}`,
      BY_PROJECT: (projectId) => `/transactions/project/${projectId}`,
      SUMMARY: (id) => `/transactions/${id}/summary`
    },
   
    // Payment request endpoints
    PAYMENT_REQUESTS: {
      BASE: '/payment-requests',
      PENDING: '/payment-requests/pending',
      APPROVED: '/payment-requests/approved',
      BY_PROJECT: (projectId) => `/payment-requests/project/${projectId}`,
      APPROVE: (id) => `/payment-requests/${id}/approve`,
      REJECT: (id) => `/payment-requests/${id}/reject`,
      CANCEL: (id) => `/payment-requests/${id}/cancel`
    }
  }
};
 
// Environment-specific configurations
const ENVIRONMENT = {
  DEVELOPMENT: {
    API_LOGGING: true,
    MOCK_DATA: false,
    CACHE_DURATION: 5 * 60 * 1000 // 5 minutes
  },
 
  PRODUCTION: {
    API_LOGGING: false,
    MOCK_DATA: false,
    CACHE_DURATION: 15 * 60 * 1000 // 15 minutes
  }
};
 
// Get current environment configuration
const getCurrentConfig = () => {
  const env = process.env.NODE_ENV || 'development';
  return {
    ...API_CONFIG,
    ...ENVIRONMENT[env.toUpperCase()]
  };
};
 
export default getCurrentConfig();
export { API_CONFIG, ENVIRONMENT };