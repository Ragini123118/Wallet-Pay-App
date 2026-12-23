import axios from 'axios';

const AUTH_API_URL = process.env.REACT_APP_AUTH_API_URL || 'http://localhost:5216/api';

const authApi = axios.create({
  baseURL: AUTH_API_URL,
  headers: {
    'Content-Type': 'application/json'
  }
});

// Request interceptor to add auth token
authApi.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('walletAppToken');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

// Response interceptor for error handling
authApi.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('walletAppToken');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

export const login = async (username, password) => {
  try {
    const response = await authApi.post('/auth/login', {
      username,
      password
    });
    
    return {
      success: true,
      data: response.data
    };
  } catch (error) {
    console.error('Login API error:', error.response?.data || error.message);
    return {
      success: false,
      message: error.response?.data?.message || 'Login failed'
    };
  }
};

export const register = async (userData) => {
  try {
    console.log('Registering user with data:', authApi.baseURL);
    const response = await authApi.post('/auth/register', userData);
    console.log('Registration API response:', response.data);
    return {
      success: true,
      message: response.data.message || 'Registration successful'
    };
  } catch (error) {
    console.error('Registration API error:', error.response?.data || error.message);
    throw new Error(error.response?.data?.message || 'Registration failed');
  }
};

export const refreshToken = async () => {
  try {
    const response = await authApi.post('/auth/refresh');
    return response.data;
  } catch (error) {
    throw new Error('Token refresh failed');
  }
};

export const logout = async () => {
  try {
    await authApi.post('/auth/logout');
  } catch (error) {
    console.error('Logout error:', error);
  }
};

export const getCurrentUser = async () => {
  try {
    const response = await authApi.get('/auth/me');
    return response.data;
  } catch (error) {
    throw new Error('Failed to get current user');
  }
};

export const updateProfile = async (userData) => {
  try {
    const response = await authApi.put('/auth/profile', userData);
    return response.data;
  } catch (error) {
    throw new Error(error.response?.data?.message || 'Profile update failed');
  }
};

export const changePassword = async (passwordData) => {
  try {
    const response = await authApi.post('/auth/change-password', passwordData);
    return response.data;
  } catch (error) {
    throw new Error(error.response?.data?.message || 'Password change failed');
  }
};

export const getUsers = async () => {
  try {
    const response = await authApi.get('/auth/users');
    return response.data;
  } catch (error) {
    console.warn('Failed to fetch users from auth service:', error.message);
    return []; // Return empty array if endpoint doesn't exist
  }
};

export default authApi;