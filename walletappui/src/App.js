import React from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import Navbar from './components/Navbar';
import 'bootstrap/dist/css/bootstrap.min.css';
import './App.css';
import Accounts from './components/Accounts/Accounts';
import ProtectedRoute from './components/ProtectedRoute';
import { AuthProvider } from './context/AuthContext';
import Projects from './components/Projects/Projects';
import Login from './components/Auth/Login';
import Register from './components/Auth/Register';
import Dashboard from './components/Dashboard';
import ProjectDetails from './components/Projects/ProjectDetails';
import ProjectAccounts from './components/ProjectAccounts/ProjectAccounts';
import Transactions from './components/Transactions/Transactions';
import PaymentRequests from './components/PaymentRequests/PaymentRequests';

function App() {
  return (
    <AuthProvider>
      <Router future={{
        v7_startTransition: true,
        v7_relativeSplatPath: true
      }}>
        <div className="App">
          <Navbar />
        </div>
        <div className="container-fluid mt-3">
          <Routes>
            <Route path="/login" element={<Login />} />
            <Route path="/register" element={<Register />} />
            {/* <Route path="/dashboard" element={<Dashboard />} /> */}
            <Route
              path="/dashboard"
              element={
                <ProtectedRoute>
                  <Dashboard />
                </ProtectedRoute>
              }
            />
            <Route
              path="/projects"
              element={
                <ProtectedRoute roles={['ProjectAdmin']}>
                  {/* <ProtectedRoute roles={['Admin']}> */}
                  <Projects />
                </ProtectedRoute>
              }
            />
            <Route
              path="/projects/:id"
              element={
                <ProtectedRoute roles={['ProjectAdmin']}>
                  <ProjectDetails />
                </ProtectedRoute>
              }
            />
            <Route
              path="/accounts"
              element={
                <ProtectedRoute roles={['AccountManager', 'ProjectAdmin']}>
                  <Accounts />
                </ProtectedRoute>
              }
            />
            <Route
              path="/project-accounts"
              element={
                <ProtectedRoute roles={['ProjectAdmin']}>
                  <ProjectAccounts />
                </ProtectedRoute>
              }
            />
            <Route
              path="/transactions"
              element={
                <ProtectedRoute>
                  <Transactions />
                </ProtectedRoute>
              }
            />
            <Route
                path="/payment-requests"
                element={
                  <ProtectedRoute>
                    <PaymentRequests />
                  </ProtectedRoute>
                }
              />
          </Routes>
        </div>
      </Router>
    </AuthProvider>
  );
}

export default App;
