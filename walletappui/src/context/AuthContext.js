import React, { createContext, useContext, useReducer, useEffect, useCallback } from 'react';
import { jwtDecode } from 'jwt-decode';
import * as authService from '../services/authService';
 
const AuthContext = createContext();
 
const initialState = {
  user: null,
  token: null,
  isAuthenticated: false,
  loading: true,
  error: null
};
 
const authReducer = (state, action) => {
  switch (action.type) {
    case 'LOGIN_SUCCESS':
      return {
        ...state,
        user: action.payload.user,
        token: action.payload.token,
        isAuthenticated: true,
        loading: false,
        error: null
      };
    case 'LOGIN_FAILURE':
      return {
        ...state,
        user: null,
        token: null,
        isAuthenticated: false,
        loading: false,
        error: action.payload
      };
    case 'LOGOUT':
      return {
        ...state,
        user: null,
        token: null,
        isAuthenticated: false,
        loading: false,
        error: null
      };
    case 'SET_LOADING':
      return {
        ...state,
        loading: action.payload
      };
    case 'CLEAR_ERROR':
      return {
        ...state,
        error: null
      };
    default:
      return state;
  }
};
 
export const AuthProvider = ({ children }) => {
  const [state, dispatch] = useReducer(authReducer, initialState);
 
  useEffect(() => {
    checkAuthState();
  }, []);
 
  const checkAuthState = () => {
    try {
      const token = localStorage.getItem('walletAppToken');
      if (token) {
        const decodedToken = jwtDecode(token);
        const currentTime = Date.now() / 1000;
       
        if (decodedToken.exp > currentTime) {
          // Extract roles - try multiple possible role field names in correct priority order
          const roleClaimKey = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';
          const roles = decodedToken[roleClaimKey] ||
                       decodedToken.role ||
                       decodedToken.Role ||
                       decodedToken.roles ||
                       [];
         
          // Handle both single role and multiple roles
          const userRoles = Array.isArray(roles) ? roles : [roles].filter(Boolean);
          const primaryRole = userRoles[0] || null;
         
          const user = {
            id: decodedToken.sub || decodedToken.nameid || decodedToken['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'],
            email: decodedToken.email || decodedToken['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'],
            username: decodedToken.unique_name || decodedToken['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] || decodedToken.sub,
            firstName: decodedToken.FirstName || decodedToken.given_name,
            lastName: decodedToken.LastName || decodedToken.family_name,
            roles: userRoles,
            role: primaryRole
          };
         
          dispatch({
            type: 'LOGIN_SUCCESS',
            payload: { user, token }
          });
        } else {
          localStorage.removeItem('walletAppToken');
          dispatch({ type: 'LOGOUT' });
        }
      } else {
        dispatch({ type: 'SET_LOADING', payload: false });
      }
    } catch (error) {
      console.error('Error checking auth state:', error);
      localStorage.removeItem('walletAppToken');
      dispatch({ type: 'LOGOUT' });
    }
  };
 
  const login = async (email, password) => {
    try {
      dispatch({ type: 'SET_LOADING', payload: true });
      const response = await authService.login(email, password);
     // const response = { success: true, data: { token: 'mocked.jwt.token' } }; // Mocked response
     console.log('Login Response1:', response.data.token);
      if (response.success) {
        const token = response.data.token;
        const decodedToken = jwtDecode(token);
        console.log('Decoded Token:', decodedToken);
        // Extract roles - try multiple possible role field names in correct priority order
        const roleClaimKey = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';
        const roles = decodedToken[roleClaimKey] ||
                     decodedToken.role ||
                     decodedToken.Role ||
                     decodedToken.roles ||
                     [];
       
        // Handle both single role and multiple roles
        const userRoles = Array.isArray(roles) ? roles : [roles].filter(Boolean);
        const primaryRole = userRoles[0] || null;
 
        const user = {
          id: decodedToken.sub || decodedToken.nameid || decodedToken['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'],
          email: decodedToken.email || decodedToken['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'],
          username: decodedToken.unique_name || decodedToken['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] || decodedToken.sub,
          firstName: decodedToken.FirstName || decodedToken.given_name,
          lastName: decodedToken.LastName || decodedToken.family_name,
          roles: userRoles,
          role: primaryRole
        };
        console.log('Decoded User:', user);
        localStorage.setItem('walletAppToken', token);
       
        dispatch({
          type: 'LOGIN_SUCCESS',
          payload: { user, token }
        });
       
        return { success: true };
      } else {
        dispatch({
          type: 'LOGIN_FAILURE',
          payload: response.message || 'Login failed'
        });
        return { success: false, message: response.message };
      }
    } catch (error) {
      const errorMessage = error.response?.data?.message || 'Login failed';
      dispatch({
        type: 'LOGIN_FAILURE',
        payload: errorMessage
      });
      return { success: false, message: errorMessage };
    }
  };
 
  const register = async (userData) => {
    try {
      dispatch({ type: 'SET_LOADING', payload: true });
      const response = await authService.register(userData);
      //const response = { success: true, message: 'Registration successful' }; // Mocked response
      dispatch({ type: 'SET_LOADING', payload: false });
      return response;
    } catch (error) {
      dispatch({ type: 'SET_LOADING', payload: false });
      throw error;
    }
  };
 
  const logout = () => {
    localStorage.removeItem('walletAppToken');
    dispatch({ type: 'LOGOUT' });
  };
 
  const clearError = useCallback(() => {
    dispatch({ type: 'CLEAR_ERROR' });
  }, []);
 
  const isProjectAdmin = useCallback(() => {
    const hasRole = state.user?.roles?.includes('ProjectAdmin') || state.user?.role === 'ProjectAdmin';
    return hasRole;
  }, [state.user]);
 
  const isAccountManager = useCallback(() => {
    const hasRole = state.user?.roles?.includes('AccountManager') || state.user?.role === 'AccountManager';
    return hasRole;
  }, [state.user]);
 
  const value = {
    ...state,
    login,
    register,
    logout,
    clearError,
    isProjectAdmin,
    isAccountManager
  };
 
  return (
    <AuthContext.Provider value={value}>
      {children}
    </AuthContext.Provider>
  );
};
 
export const useAuth = () => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};
 
export default AuthContext;