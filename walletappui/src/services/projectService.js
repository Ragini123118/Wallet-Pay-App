import axios from 'axios';

const PROJECT_API_URL = process.env.REACT_APP_PROJECT_API_URL || 'http://localhost:5011/api';

const projectApi = axios.create({
  baseURL: PROJECT_API_URL,
  headers: {
    'Content-Type': 'application/json'
  }
});

// Request interceptor to add auth token
projectApi.interceptors.request.use(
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
projectApi.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('walletAppToken');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

// Project Services
export const getProjects = async () => {
  try {
    const response = await projectApi.get('/projects');
    const result = response.data.data || response.data.Data || response.data;
    return result;
  } catch (error) {
    console.error('Error fetching projects:', error.response?.data?.message || error.message);
    throw new Error(error.response?.data?.message || 'Failed to fetch projects');
  }
};

export const getProjectById = async (id) => {
  try {
    const response = await projectApi.get(`/projects/${id}`);
    const result = response.data.data || response.data.Data || response.data;
    return result;
  } catch (error) {
    console.error('Error fetching project:', error.response?.data?.message || error.message);
    throw new Error(error.response?.data?.message || 'Failed to fetch project');
  }
};

export const createProject = async (projectData) => {
  try {
    const response = await projectApi.post('/projects', projectData);
    const result = response.data.data || response.data.Data || response.data;
    return result;
  } catch (error) {
    console.error('Error creating project:', error.response?.data?.message || error.message);
    throw new Error(error.response?.data?.message || 'Failed to create project');
  }
};

export const updateProject = async (id, projectData) => {
  try {
    console.log('Updating project:', { id, projectData });
    const response = await projectApi.put(`/projects/${id}`, projectData);
    console.log('Update response:', response.data);
    return response.data.data || response.data.Data || response.data; // Handle ApiResponse wrapper
  } catch (error) {
    console.error('Update project error:', {
      status: error.response?.status,
      data: error.response?.data,
      message: error.message
    });
    throw new Error(error.response?.data?.message || error.response?.data?.Message || 'Failed to update project');
  }
};

export const deleteProject = async (id) => {
  try {
    await projectApi.delete(`/projects/${id}`);
    return { success: true };
  } catch (error) {
    console.error('Error deleting project:', error.response?.data?.message || error.message);
    throw new Error(error.response?.data?.message || 'Failed to delete project');
  }
};

export const getProjectSummaries = async () => {
  try {
    const response = await projectApi.get('/projects/summaries');
    const result = response.data.data || response.data.Data || response.data;
    return result;
  } catch (error) {
    console.error('Error fetching project summaries:', error.response?.data?.message || error.message);
    throw new Error(error.response?.data?.message || 'Failed to fetch project summaries');
  }
};

// Account Services
export const getAccountsByProject = async (projectId) => {
  try {
    const response = await projectApi.get(`/accounts/project/${projectId}`);
    const result = response.data.data || response.data.Data || response.data;
    return result;
  } catch (error) {
    console.error('Error fetching project accounts:', error.response?.data?.message || error.message);
    throw new Error(error.response?.data?.message || 'Failed to fetch project accounts');
  }
};

export const getAccounts = async () => {
  try {
    const timestamp = new Date().getTime();
    const response = await projectApi.get(`/accounts?_t=${timestamp}`);
    const result = response.data.data || response.data.Data || response.data;
    return result;
  } catch (error) {
    console.error('Error fetching accounts:', error.response?.data?.message || error.message);
    throw new Error(error.response?.data?.message || 'Failed to fetch accounts');
  }
};

export const getAllAccessibleAccounts = async () => {
  try {
    const timestamp = new Date().getTime();
    const response = await projectApi.get(`/accounts/all-accessible?_t=${timestamp}`);
    const result = response.data.data || response.data.Data || response.data;
    return result;
  } catch (error) {
    console.error('Error fetching accessible accounts:', error.response?.data?.message || error.message);
    throw new Error(error.response?.data?.message || 'Failed to fetch all accessible accounts');
  }
};

export const getAccountById = async (id) => {
  try {
    const response = await projectApi.get(`/accounts/${id}`);
    return response.data.data || response.data.Data || response.data; // Handle ApiResponse wrapper
  } catch (error) {
    throw new Error(error.response?.data?.message || 'Failed to fetch account');
  }
};

export const getMasterAccount = async (projectId) => {
  try {
    const response = await projectApi.get(`/accounts/master/${projectId}`);
    const result = response.data.data || response.data.Data || response.data;
    return result;
  } catch (error) {
    console.error('Error fetching master account:', error.response?.data?.message || error.message);
    throw new Error(error.response?.data?.message || 'Failed to fetch master account');
  }
};

export const createAccount = async (accountData) => {
  try {
    const response = await projectApi.post('/accounts', accountData);
    return response.data.data || response.data.Data || response.data; // Handle ApiResponse wrapper
  } catch (error) {
    throw new Error(error.response?.data?.message || 'Failed to create account');
  }
};

export const updateAccount = async (id, accountData) => {
  try {
    const response = await projectApi.put(`/accounts/${id}`, accountData);
    return response.data.data || response.data.Data || response.data; // Handle ApiResponse wrapper
  } catch (error) {
    throw new Error(error.response?.data?.message || 'Failed to update account');
  }
};

export const deleteAccount = async (id) => {
  try {
    await projectApi.delete(`/accounts/${id}`);
    return { success: true };
  } catch (error) {
    throw new Error(error.response?.data?.message || 'Failed to delete account');
  }
};

export const changeAccountOwner = async (id, newOwnerId) => {
  try {
    const response = await projectApi.put(`/accounts/${id}/change-owner`, { newOwnerId });
    return response.data.data || response.data.Data || response.data; // Handle ApiResponse wrapper
  } catch (error) {
    throw new Error(error.response?.data?.message || 'Failed to change account owner');
  }
};

// Transaction Services
export const getTransactions = async () => {
  try {
    const response = await projectApi.get('/transactions');
    const result = response.data.data || response.data.Data || response.data;
    return result;
  } catch (error) {
    console.error('Error fetching transactions:', error.response?.data?.message || error.message);
    throw new Error(error.response?.data?.message || 'Failed to fetch transactions');
  }
};

export const withdraw = async (transactionData) => {
  try {
    const response = await projectApi.post('/transactions/withdraw', transactionData);
    return response.data.data || response.data.Data || response.data;
  } catch (error) {
    throw new Error(error.response?.data?.message || 'Failed to process withdrawal');
  }
};

export const transfer = async (transactionData) => {
  try {
    const response = await projectApi.post('/transactions/transfer', transactionData);
    return response.data.data || response.data.Data || response.data;
  } catch (error) {
    throw new Error(error.response?.data?.message || 'Failed to process transfer');
  }
};

// Payment Request Services
export const getPaymentRequests = async () => {
  try {
    const response = await projectApi.get('/payment-requests');
    const result = response.data.data || response.data.Data || response.data;
    return result;
  } catch (error) {
    console.error('Error fetching payment requests:', error.response?.data?.message || error.message);
    throw new Error(error.response?.data?.message || 'Failed to fetch payment requests');
  }
};

export const getPendingPaymentRequests = async () => {
  try {
    const response = await projectApi.get('/payment-requests/pending');
    const result = response.data.data || response.data.Data || response.data;
    return result;
  } catch (error) {
    console.error('Error fetching pending payment requests:', error.response?.data?.message || error.message);
    throw new Error(error.response?.data?.message || 'Failed to fetch pending payment requests');
  }
};

export const createPaymentRequest = async (requestData) => {
  try {
    console.log('Creating payment request:', requestData);
    const response = await projectApi.post('/payment-requests', requestData);
    console.log('Payment request response:', response.data);
    return response.data.data || response.data.Data || response.data;
  } catch (error) {
    console.error('Payment request creation error:', {
      status: error.response?.status,
      data: error.response?.data,
      message: error.message
    });
    throw new Error(error.response?.data?.message || error.response?.data?.Message || 'Failed to create payment request');
  }
};

export const approvePaymentRequest = async (id, approvalData) => {
  try {
    const response = await projectApi.post(`/payment-requests/${id}/approve`, approvalData);
    const result = response.data.data || response.data.Data || response.data;
    return result;
  } catch (error) {
    console.error('Error approving payment request:', error.response?.data?.message || error.message);
    throw new Error(error.response?.data?.message || 'Failed to approve payment request');
  }
};

export const rejectPaymentRequest = async (id, rejectionData) => {
  try {
    const response = await projectApi.post(`/payment-requests/${id}/reject`, rejectionData);
    return response.data.data || response.data.Data || response.data;
  } catch (error) {
    throw new Error(error.response?.data?.message || 'Failed to reject payment request');
  }
};

export const createMissingMasterAccounts = async () => {
  try {
    const response = await projectApi.post('/accounts/create-missing-master-accounts');
    const result = response.data.data || response.data.Data || response.data;
    return result;
  } catch (error) {
    console.error('Error creating missing master accounts:', error.response?.data?.message || error.message);
    throw new Error(error.response?.data?.message || 'Failed to create missing master accounts');
  }
};

export default projectApi;
